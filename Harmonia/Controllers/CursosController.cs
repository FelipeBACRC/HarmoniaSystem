using Harmonia.EF;
using Harmonia.Models;
using Harmonia.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace Harmonia.Controllers
{
    public class CursosController : Controller
    {
        [HttpGet]
        [FiltroProfesores]
        public ActionResult ConsultarMisCursosAsignados()
        {
            int idProfesor = (int)Session["IdUsuario"];

            using (var dbContext = new HarmoniaDBEntities())
            {
                var cursos = dbContext.Curso
                    .Where(c => c.ProfesorId == idProfesor && c.Activo == true)
                    .Select(c => new CursoModel
                    {
                        Id = c.Id,
                        Nombre = c.Nombre,
                        RequiereInstrumento = c.RequiereInstrumento,
                        ProfesorId = c.ProfesorId,
                        TotalEstudiantes = c.Matricula.Count(),
                        ImagenRuta = c.ImagenRuta,

                        // NUEVO
                        Activo = c.Activo,

                        Profesor = new UsuarioModel
                        {
                            Id = c.Usuario.Id,
                            Nombre = c.Usuario.Nombre,
                            Apellido = c.Usuario.Apellido,
                            Email = c.Usuario.Email,
                            Telefono = c.Usuario.Telefono,
                            Direccion = c.Usuario.Direccion,
                            RolId = c.Usuario.RolId,
                            Rol = new RolModel
                            {
                                Id = c.Usuario.Rol.Id,
                                Nombre = c.Usuario.Rol.Nombre,
                                Descripcion = c.Usuario.Rol.Descripcion
                            }
                        },

                        Horarios = c.Horario.Select(h => new HorarioInputVM
                        {
                            Id = h.Id,
                            CursoId = h.CursoId,
                            DiaId = h.DiaId,
                            HoraId = h.HoraId,
                            AulaId = h.AulaId,
                            DiaNombre = h.DiaSemana.NombreDia,
                            HoraDescripcion = h.HorarioCurso.Horario,
                            AulaNombre = h.Aula.Nombre
                        }).ToList()
                    })
                    .ToList();

                return View(cursos);
            }
        }

        [HttpGet]
        [FiltroProfesores]
        public ActionResult CursoInformacion(int id, int clase = 1)
        {
            using (var db = new HarmoniaDBEntities())
            {
                var curso = db.Curso
                    .Where(c => c.Id == id)
                    .Select(c => new CursoModel
                    {
                        Id = c.Id,
                        Nombre = c.Nombre,
                        RequiereInstrumento = c.RequiereInstrumento,
                        ProfesorId = c.ProfesorId,

                        // NUEVO
                        Activo = c.Activo
                    })
                    .FirstOrDefault();

                if (curso == null)
                    return HttpNotFound("Curso no encontrado.");

                // NUEVO – PROFESORES NO PUEDEN VER CURSO INACTIVO
                if (!curso.Activo)
                    return RedirectToAction("CursoInactivoAviso");

                curso.Dias = db.DiaSemana
                    .Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.NombreDia })
                    .ToList() ?? new List<SelectListItem>();

                curso.Horas = db.HorarioCurso
                    .Select(h => new SelectListItem { Value = h.Id.ToString(), Text = h.Horario })
                    .ToList() ?? new List<SelectListItem>();

                curso.Aulas = db.Aula
                    .Select(a => new SelectListItem { Value = a.Id.ToString(), Text = a.Nombre })
                    .ToList() ?? new List<SelectListItem>();

                var horarios = db.Horario
                    .Where(h => h.CursoId == id)
                    .Select(h => new HorarioInputVM
                    {
                        Id = h.Id,
                        CursoId = h.CursoId,
                        DiaId = h.DiaId,
                        DiaNombre = h.DiaSemana != null ? h.DiaSemana.NombreDia : "(Sin día)",
                        HoraId = h.HoraId,
                        HoraDescripcion = h.HorarioCurso != null ? h.HorarioCurso.Horario : "(Sin hora)",
                        AulaId = h.AulaId,
                        AulaNombre = h.Aula != null ? h.Aula.Nombre : "(Sin aula)",
                        EstudiantesSeleccionados = h.Matricula
                                                     .Select(m => m.EstudianteId.ToString())
                                                     .ToList()
                    })
                    .ToList();

                curso.Horarios = horarios;

                var horarioIds = horarios.Select(h => h.Id).ToList();

                var estudiantes = db.Matricula
                    .Where(m => m.CursoId == id)
                    .Join(db.Usuario,
                          m => m.EstudianteId,
                          u => u.Id,
                          (m, u) => u)
                    .Distinct()
                    .ToList()
                    .Select(u => new UsuarioModel
                    {
                        Id = u.Id,
                        Nombre = u.Nombre,
                        Apellido = u.Apellido,
                        Email = u.Email,
                        Telefono = u.Telefono,
                        EstadoAsistenciaId = db.Asistencia
                                                .Where(a => a.EstudianteId == u.Id
                                                         && a.NumeroClase == clase
                                                         && horarioIds.Contains(a.HorarioId))
                                                .Select(a => (int?)a.EstadoId)
                                                .FirstOrDefault(),
                        EstadoAsistencia = db.Asistencia
                                                .Where(a => a.EstudianteId == u.Id
                                                         && a.NumeroClase == clase
                                                         && horarioIds.Contains(a.HorarioId))
                                                .Select(a => new EstadoAsistenciaModel
                                                {
                                                    Id = a.EstadoAsistencia.Id,
                                                    NombreEstado = a.EstadoAsistencia.NombreEstado
                                                })
                                                .FirstOrDefault()
                    })
                    .ToList();

                ViewBag.EstudianteList = estudiantes;
                ViewBag.NumeroClase = clase;

                return View(curso);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [FiltroProfesores]
        public ActionResult GuardarHorarios(CursoModel model)
        {
            using (var db = new HarmoniaDBEntities())
            {
                var curso = db.Curso.FirstOrDefault(c => c.Id == model.Id);
                if (curso == null)
                    return HttpNotFound();

                // --- Manejo de matrículas ---
                var matriculasPrevias = db.Matricula.Where(m => m.CursoId == curso.Id).ToList();
                db.Matricula.RemoveRange(matriculasPrevias);
                db.SaveChanges();

                // --- Manejo de horarios ---
                foreach (var h in model.Horarios)
                {
                    // Buscar si ya existe el horario
                    var horarioExistente = db.Horario.FirstOrDefault(x =>
                        x.CursoId == curso.Id &&
                        x.DiaId == h.DiaId &&
                        x.HoraId == h.HoraId);

                    if (horarioExistente != null)
                    {
                        // Actualizar campos que puedan cambiar
                        horarioExistente.AulaId = h.AulaId;
                        db.Entry(horarioExistente).State = System.Data.Entity.EntityState.Modified;
                    }
                    else
                    {
                        // Agregar horario nuevo
                        db.Horario.Add(new Horario
                        {
                            CursoId = curso.Id,
                            DiaId = h.DiaId,
                            HoraId = h.HoraId,
                            AulaId = h.AulaId
                        });
                    }
                }

                db.SaveChanges();

                // --- Agregar matrículas según horarios actualizados ---
                foreach (var h in model.Horarios)
                {
                    var horarioGuardado = db.Horario.FirstOrDefault(x =>
                        x.CursoId == curso.Id &&
                        x.DiaId == h.DiaId &&
                        x.HoraId == h.HoraId &&
                        x.AulaId == h.AulaId);

                    if (horarioGuardado != null && h.EstudiantesSeleccionados != null)
                    {
                        foreach (var est in h.EstudiantesSeleccionados)
                        {
                            if (int.TryParse(est, out int estId))
                            {
                                db.Matricula.Add(new Matricula
                                {
                                    CursoId = curso.Id,
                                    HorarioId = horarioGuardado.Id,
                                    EstudianteId = estId,
                                    FechaMatricula = DateTime.Today
                                });
                            }
                        }
                    }
                }

                db.SaveChanges();
            }

            TempData["msg"] = "Horarios actualizados correctamente.";
            return RedirectToAction("CursoInformacion", new { id = model.Id });
        }


        [HttpGet]
        [FiltroProfesores]
        public ActionResult CalificarEstudiante(int id)
        {
            using (var db = new HarmoniaDBEntities())
            {
                var curso = db.Curso.FirstOrDefault(c => c.Id == id);
                if (curso == null)
                    return HttpNotFound();

                var estudiantes = db.Matricula
                    .Where(m => m.CursoId == id)
                    .Select(m => m.Usuario)
                    .ToList();

                var calificaciones = estudiantes.Select(e =>
                {
                    var cal = db.Calificacion
                        .FirstOrDefault(c => c.CursoId == id && c.EstudianteId == e.Id);

                    return new CalificacionModel
                    {
                        Id = cal?.Id ?? 0,
                        EstudianteId = e.Id,
                        NombreEstudiante = e.Nombre + " " + e.Apellido,
                        CursoId = id,
                        Nota = cal?.Nota ?? 0,
                        Retroalimentacion = cal?.Retroalimentacion ?? "",
                        Estado = cal?.Estado ?? false
                    };
                }).ToList();

                var model = new CalificacionViewModel
                {
                    Curso = new CursoModel { Id = curso.Id, Nombre = curso.Nombre },
                    Calificaciones = calificaciones
                };

                return View(model);
            }
        }

        [HttpPost]
        [FiltroProfesores]
        public ActionResult GuardarCalificaciones(CalificacionViewModel model)
        {
            using (var db = new HarmoniaDBEntities())
            {
                foreach (var cal in model.Calificaciones)
                {
                    var existente = db.Calificacion
                        .FirstOrDefault(c => c.CursoId == model.Curso.Id && c.EstudianteId == cal.EstudianteId);

                    bool estado = cal.Nota >= 70;

                    if (existente == null)
                    {
                        var nueva = new Calificacion
                        {
                            EstudianteId = cal.EstudianteId,
                            CursoId = model.Curso.Id,
                            Nota = cal.Nota,
                            Estado = cal.Nota >= 70,
                            Retroalimentacion = cal.Retroalimentacion
                        };
                        db.Calificacion.Add(nueva);
                    }
                    else
                    {
                        existente.Nota = cal.Nota;
                        existente.Retroalimentacion = cal.Retroalimentacion;
                        existente.Estado = estado;
                    }
                }

                db.SaveChanges();
            }

            TempData["Mensaje"] = "Calificaciones guardadas correctamente.";
            return RedirectToAction("CursoInformacion", new { id = model.Curso.Id });
        }

        [HttpPost]
        public ActionResult GuardarAsistencia(int cursoId, int clase, List<int> estudiantesIds)
        {
            if (estudiantesIds == null || estudiantesIds.Count == 0)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "No se enviaron estudiantes.");

            using (var dbContext = new HarmoniaDBEntities())
            {
                var horarioId = dbContext.Horario
                    .Where(h => h.CursoId == cursoId)
                    .Select(h => h.Id)
                    .FirstOrDefault();

                foreach (var estudianteId in estudiantesIds)
                {
                    string key = "presente_" + estudianteId;
                    bool presente = Request.Form[key] == "true";

                    var asistencia = dbContext.Asistencia
                        .FirstOrDefault(a => a.HorarioId == horarioId &&
                                             a.EstudianteId == estudianteId &&
                                             a.NumeroClase == clase);

                    if (asistencia != null)
                    {
                        asistencia.EstadoId = presente ? 1 : 2;
                    }
                    else
                    {
                        dbContext.Asistencia.Add(new Asistencia
                        {
                            HorarioId = horarioId,
                            EstudianteId = estudianteId,
                            NumeroClase = clase,
                            EstadoId = presente ? 1 : 2
                        });
                    }
                }

                dbContext.SaveChanges();
            }
            return RedirectToAction("CursoInformacion", new { id = cursoId, clase = clase });
        }

        [HttpGet]
        [FiltroProfesores]
        public ActionResult AsignarTarea(int cursoId, int numeroClase = 1)
        {
            var model = new TrabajoClaseVM();
            ViewBag.CursoId = cursoId;
            ViewBag.NumeroClase = numeroClase;
            return PartialView("_ModalAsignarTarea", model);
        }

        [HttpPost]
        [FiltroProfesores]
        public ActionResult AsignarTarea(TrabajoClaseVM model, HttpPostedFileBase Archivo, int CursoId, int NumeroClase)
        {
            if (model.FechaEntrega < DateTime.Now)
            {
                ModelState.AddModelError("FechaEntrega", "La fecha de entrega no puede ser anterior a hoy.");
            }

            if (ModelState.IsValid)
            {
                string rutaArchivo = null;

                if (Archivo != null && Archivo.ContentLength > 0)
                {
                    string nombreArchivo = System.IO.Path.GetFileName(Archivo.FileName);
                    rutaArchivo = "~/TareaProfesor/" + nombreArchivo;
                    string rutaFisica = Server.MapPath(rutaArchivo);
                    Archivo.SaveAs(rutaFisica);
                }

                using (var db = new HarmoniaDBEntities())
                {
                    var tarea = new TrabajoClase
                    {
                        CursoId = CursoId,
                        NumeroClase = NumeroClase,
                        Titulo = model.Titulo,
                        Descripcion = model.Descripcion,
                        FechaEntrega = model.FechaEntrega,
                        ArchivoRuta = rutaArchivo
                    };

                    db.TrabajoClase.Add(tarea);
                    db.SaveChanges();
                }

                return RedirectToAction("CursoInformacion", new { id = CursoId, clase = NumeroClase });
            }

            ViewBag.CursoId = CursoId;
            ViewBag.NumeroClase = NumeroClase;
            return PartialView("_ModalAsignarTarea", model);
        }


        [HttpPost]
        [FiltroAdministrador] 
        public ActionResult CambiarEstadoCurso(int id, bool activo)
        {
            using (var db = new HarmoniaDBEntities())
            {
                var curso = db.Curso.FirstOrDefault(c => c.Id == id);
                if (curso == null)
                    return HttpNotFound();

                curso.Activo = activo;
                db.SaveChanges();
            }

            TempData["Mensaje"] = "Estado del curso actualizado correctamente.";
            return RedirectToAction("Gestion", "GestionAcademica");
        }


        // NUEVO: VISTA PARA AVISO
        public ActionResult CursoInactivoAviso()
        {
            return View();
        }
    }
}
