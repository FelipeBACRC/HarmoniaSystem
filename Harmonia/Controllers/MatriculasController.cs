using Harmonia.EF;
using Harmonia.Models;
using Harmonia.Models.Security;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Harmonia.Controllers
{
    public class MatriculasController : Controller
    {
        private HarmoniaDBEntities db = new HarmoniaDBEntities();

        [FiltroSesion]
        [HttpGet]
        public ActionResult ListarCursos()
        {
            int usuarioActual = Convert.ToInt32(Session["Id"]);

            var cursos = (from c in db.Curso
                          join u in db.Usuario on c.ProfesorId equals u.Id
                          select new CursoListadoModel
                          {
                              CursoId = c.Id,
                              NombreCurso = c.Nombre,
                              Profesor = u.Nombre + " " + u.Apellido,
                              RequiereInstrumento = c.RequiereInstrumento,
                              ImagenRuta = c.ImagenRuta,
                              YaMatriculado = db.Matricula.Any(m => m.CursoId == c.Id && m.EstudianteId == usuarioActual)
                          })
                          .ToList();

            return View(cursos);
        }

        [FiltroSesion]
        [HttpGet]
        public JsonResult ObtenerHorariosPorCurso(int cursoId)
        {
            var horarios = (from h in db.Horario
                            join d in db.DiaSemana on h.DiaId equals d.Id
                            join hc in db.HorarioCurso on h.HoraId equals hc.Id
                            join a in db.Aula on h.AulaId equals a.Id
                            where h.CursoId == cursoId
                            select new
                            {
                                HorarioId = h.Id,
                                Dia = d.NombreDia,
                                Hora = hc.Horario,
                                Aula = a.Nombre
                            }).ToList();

            return Json(horarios, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Inscribirme(int cursoId, int horarioId)
        {
            int estudianteUsuarioId = Convert.ToInt32(Session["Id"]);

            var ya = db.Matricula.FirstOrDefault(m =>
                m.EstudianteId == estudianteUsuarioId &&
                m.CursoId == cursoId &&
                m.HorarioId == horarioId);

            if (ya != null)
            {
                TempData["MatriculaMensaje"] = "Ya estás matriculado en este horario.";
                return RedirectToAction("MisMatriculas");
            }

            db.Matricula.Add(new Matricula
            {
                EstudianteId = estudianteUsuarioId,
                CursoId = cursoId,
                HorarioId = horarioId,
                FechaMatricula = DateTime.Today
            });

            db.SaveChanges();

            TempData["MatriculaMensaje"] = "Matrícula realizada con éxito.";
            return RedirectToAction("MisMatriculas");
        }



        [FiltroSesion]
        [HttpGet]
        public ActionResult MisMatriculas()
        {
            int estudianteUsuarioId = Convert.ToInt32(Session["Id"]);

            using (var db = new HarmoniaDBEntities())
            {
                var data = (from m in db.Matricula
                            where m.EstudianteId == estudianteUsuarioId
                            join c in db.Curso on m.CursoId equals c.Id
                            join h in db.Horario on m.HorarioId equals h.Id // ✅ Solo el horario que matriculó
                            join a in db.Aula on h.AulaId equals a.Id
                            join u in db.Usuario on c.ProfesorId equals u.Id
                            join hc in db.HorarioCurso on h.HoraId equals hc.Id
                            join d in db.DiaSemana on h.DiaId equals d.Id
                            orderby m.FechaMatricula descending
                            select new MatriculaResumenModel
                            {
                                CursoId = c.Id,
                                NombreCurso = c.Nombre,
                                Profesor = u.Nombre + " " + u.Apellido,
                                Aula = a.Nombre,
                                HoraCurso = hc.Horario,
                                DiaCurso = d.NombreDia,
                                FechaMatricula = m.FechaMatricula
                            })
                            .ToList();

                return View(data);
            }
        }


        [FiltroSesion]
        [HttpGet]
        public ActionResult MiAgenda()
        {
            int estudianteUsuarioId = Convert.ToInt32(Session["Id"]);

            using (var db = new HarmoniaDBEntities())
            {
                var agenda = (from m in db.Matricula
                              where m.EstudianteId == estudianteUsuarioId
                              join h in db.Horario on m.HorarioId equals h.Id
                              join c in db.Curso on h.CursoId equals c.Id
                              join a in db.Aula on h.AulaId equals a.Id
                              join d in db.DiaSemana on h.DiaId equals d.Id
                              join ho in db.HorarioCurso on h.HoraId equals ho.Id
                              let solicitud = db.SolicitudReposicion
                                                .Where(sr => sr.HorarioId == h.Id && sr.EstudianteId == estudianteUsuarioId)
                                                .OrderByDescending(sr => sr.FechaSolicitud)
                                                .FirstOrDefault()
                              orderby d.Id, ho.Horario
                              select new ClaseAgendaModel
                              {
                                  HorarioId = h.Id,
                                  CursoId = c.Id,
                                  NombreCurso = c.Nombre,
                                  Dia = d.NombreDia,
                                  Hora = ho.Horario,
                                  Aula = a.Nombre,
                                  SolicitudReposicionId = solicitud != null ? (int?)solicitud.Id : null,
                                  EstadoReposicion = solicitud != null ? solicitud.Estado : null
                              })
                              .ToList();

                return View(agenda);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult SolicitarReposicion(int horarioId, string motivo)
        {
            int estudianteUsuarioId = Convert.ToInt32(Session["Id"]);

            motivo = (motivo ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(motivo))
            {
                return Json(new { success = false, message = "Debe indicar el motivo de la reposición." });
            }

            if (motivo.Length > 500)
            {
                return Json(new { success = false, message = "El motivo no puede exceder 500 caracteres." });
            }

            var matriculado = db.Matricula.Any(m => m.EstudianteId == estudianteUsuarioId && m.HorarioId == horarioId);

            if (!matriculado)
            {
                return Json(new { success = false, message = "No se encontró el horario asociado a tu matrícula." });
            }

            var solicitudActual = db.SolicitudReposicion
                                    .Where(sr => sr.EstudianteId == estudianteUsuarioId && sr.HorarioId == horarioId)
                                    .OrderByDescending(sr => sr.FechaSolicitud)
                                    .FirstOrDefault();

            if (solicitudActual == null || !string.Equals(solicitudActual.Estado, "Enviada", StringComparison.OrdinalIgnoreCase))
            {
                var nueva = new SolicitudReposicion
                {
                    EstudianteId = estudianteUsuarioId,
                    HorarioId = horarioId,
                    Motivo = motivo,
                    Estado = "Enviada",
                    FechaSolicitud = DateTime.Now
                };

                db.SolicitudReposicion.Add(nueva);
                db.SaveChanges();

                solicitudActual = nueva;
            }

            return Json(new
            {
                success = true,
                solicitudId = solicitudActual.Id,
                estado = solicitudActual.Estado
            });
        }

        [FiltroSesion]
        [HttpGet]
        public ActionResult HistorialAcademico()
        {
            int estudianteUsuarioId = Convert.ToInt32(Session["Id"]);

            using (var db = new HarmoniaDBEntities())
            {
                var model = new HistorialAcademicoModel();

                var cursos = (from m in db.Matricula
                              where m.EstudianteId == estudianteUsuarioId
                              join c in db.Curso on m.CursoId equals c.Id
                              join p in db.Usuario on c.ProfesorId equals p.Id
                              select new
                              {
                                  CursoId = c.Id,
                                  NombreCurso = c.Nombre,
                                  Profesor = p.Nombre + " " + p.Apellido
                              })
                              .Distinct()
                              .ToList();

                int idPresente = db.EstadoAsistencia
                                 .Where(e => e.NombreEstado == "Presente")
                                 .Select(e => e.Id)
                                 .FirstOrDefault();

                foreach (var c in cursos)
                {
                    var asist = (from a in db.Asistencia
                                 join h in db.Horario on a.HorarioId equals h.Id
                                 join e in db.EstadoAsistencia on a.EstadoId equals e.Id
                                 join d in db.DiaSemana on h.DiaId equals d.Id
                                 join ho in db.HorarioCurso on h.HoraId equals ho.Id
                                 where a.EstudianteId == estudianteUsuarioId && h.CursoId == c.CursoId
                                 select new
                                 {
                                     a.HorarioId,
                                     a.NumeroClase,
                                     Dia = d.NombreDia,
                                     Hora = ho.Horario,
                                     Estado = e.NombreEstado,
                                     a.EstadoId
                                 }).ToList();

                    int total = asist.Count;
                    int presentes = asist.Count(x => x.EstadoId == idPresente);
                    int ausentes = total - presentes;

                    var detalle = asist
                        .OrderBy(x => x.Hora)
                        .Select(x => new ClaseAsistenciaModel
                        {
                            HorarioId = x.HorarioId,
                            NumeroClase = x.NumeroClase,
                            Dia = x.Dia,
                            Hora = x.Hora,
                            Estado = x.Estado
                        })
                        .ToList();

                    model.Cursos.Add(new CursoHistorialModel
                    {
                        CursoId = c.CursoId,
                        NombreCurso = c.NombreCurso,
                        Profesor = c.Profesor,
                        TotalClases = total,
                        Presentes = presentes,
                        Ausentes = ausentes,
                        PorcentajeAsistencia = total > 0 ? (presentes * 100.0 / total) : 0.0,
                        Detalle = detalle
                    });
                }

                return View(model);
            }
        }

    }
}