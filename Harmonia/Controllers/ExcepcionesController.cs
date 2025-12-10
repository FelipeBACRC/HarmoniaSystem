using Harmonia.EF;
using Harmonia.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Harmonia.Controllers
{
    public class ExcepcionesController : Controller
    {
        // GET: /Excepciones/Crear?cursoId=123&fecha=2025-10-22
        [HttpGet]
        public ActionResult Crear(int cursoId, DateTime? fecha = null)
        {
            var u = Session["Usuario"] as UsuarioModel;
            if (u == null || u.RolId != 2) return RedirectToAction("Principal", "Home");

            using (var db = new HarmoniaDBEntities())
            {
                var curso = db.Curso.FirstOrDefault(c => c.Id == cursoId);
                if (curso == null) return HttpNotFound();

                var vm = new SolicitudExcepcionCreateVM
                {
                    CursoId = cursoId,
                    CursoNombre = curso.Nombre,
                    FechaClase = (fecha ?? DateTime.Today).Date,
                    Tipos = db.TipoExcepcion
                              .Where(t => t.Activa)
                              .OrderBy(t => t.Nombre)
                              .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Nombre })
                              .ToList(),
                    Horarios = db.Horario.Where(h => h.CursoId == cursoId)
                              .Select(h => new SelectListItem
                              {
                                  Value = h.Id.ToString(),
                                  Text = h.DiaSemana.NombreDia + " - " + h.HorarioCurso.Horario + " - Aula " + h.Aula.Nombre
                              })
                              .ToList()
                };

                return View("Crear", vm);
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Crear(SolicitudExcepcionCreateVM vm)
        {
            var u = Session["Usuario"] as UsuarioModel;
            if (u == null || u.RolId != 2) return RedirectToAction("Principal", "Home");

            if (!ModelState.IsValid) return View("Crear", vm);

            using (var db = new HarmoniaDBEntities())
            {
                bool yaExiste = db.SolicitudExcepcion.Any(s =>
                    s.EstudianteId == u.Id &&
                    s.CursoId == vm.CursoId &&
                    s.FechaClase == vm.FechaClase &&
                    s.Estado == "Pendiente");

                if (yaExiste)
                {
                    ModelState.AddModelError("", "Ya existe una solicitud pendiente para ese curso y fecha.");
                    vm.Tipos = db.TipoExcepcion.Where(t => t.Activa)
                               .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Nombre }).ToList();
                    vm.Horarios = db.Horario.Where(h => h.CursoId == vm.CursoId)
                                 .Select(h => new SelectListItem { Value = h.Id.ToString(), Text = h.DiaSemana.NombreDia + " - " + h.HorarioCurso.Horario }).ToList();
                    return View("Crear", vm);
                }

                db.SolicitudExcepcion.Add(new SolicitudExcepcion
                {
                    EstudianteId = u.Id,
                    CursoId = vm.CursoId,
                    HorarioId = vm.HorarioId,
                    FechaClase = vm.FechaClase.Date,
                    TipoExcepcionId = vm.TipoExcepcionId,
                    Motivo = vm.MotivoTexto,
                    Estado = "Pendiente",
                    FechaSolicitud = DateTime.Now
                });
                db.SaveChanges();
            }

            TempData["MatriculaMensaje"] = "Solicitud enviada. Te notificaremos cuando sea revisada.";
            return RedirectToAction("MisMatriculas", "Matriculas");
        }

        // Bandeja para Admin (1) y Profesor (3)
        [HttpGet]
        public ActionResult Pendientes()
        {
            var u = Session["Usuario"] as UsuarioModel;
            if (u == null || (u.RolId != 1 && u.RolId != 3))
                return RedirectToAction("Principal", "Home");

            using (var db = new HarmoniaDBEntities())
            {
                var q = db.SolicitudExcepcion
                         .Where(s => s.Estado == "Pendiente")
                         .OrderByDescending(s => s.FechaSolicitud)
                         .Select(s => new SolicitudExcepcionListItemVM
                         {
                             Id = s.Id,
                             Estudiante = s.Usuario.Nombre + " " + s.Usuario.Apellido,
                             Curso = s.Curso.Nombre,
                             FechaClase = s.FechaClase,
                             Tipo = s.TipoExcepcion.Nombre,
                             Estado = s.Estado
                         })
                         .ToList();

                return View("Pendientes", q);
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Aprobar(int id) => CambiarEstado(id, true);

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Rechazar(int id) => CambiarEstado(id, false);

        private ActionResult CambiarEstado(int id, bool aprobar)
        {
            var u = Session["Usuario"] as UsuarioModel;
            if (u == null || (u.RolId != 1 && u.RolId != 3))
                return RedirectToAction("Principal", "Home");

            using (var db = new HarmoniaDBEntities())
            {
                var s = db.SolicitudExcepcion.FirstOrDefault(x => x.Id == id);
                if (s == null) return HttpNotFound();

                s.Estado = aprobar ? "Aprobada" : "Rechazada";
                s.RevisadoPorId = u.Id;
                s.FechaRespuesta = DateTime.Now;

                db.SaveChanges();
            }
            return RedirectToAction("Pendientes");
        }
    }
}
