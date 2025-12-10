using Harmonia.EF;
using Harmonia.Models;
using Harmonia.Models.Security;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Harmonia.Controllers
{
    [FiltroSesion]
    public class EvaluacionDocenteController : Controller
    {
        private readonly HarmoniaDBEntities db = new HarmoniaDBEntities();

        [HttpGet]
        [FiltroAdministrador]
        public ActionResult Index()
        {
            var ahora = DateTime.Now;

            var listado = db.EvaluacionDocente
                .OrderByDescending(e => e.FechaCreacion)
                .ToList()
                .Select(e => new EvaluacionDocenteListadoVM
                {
                    Id = e.Id,
                    Titulo = e.Titulo,
                    Descripcion = e.Descripcion,
                    FechaInicio = e.FechaInicio,
                    FechaFin = e.FechaFin,
                    Publicado = e.Publicado,
                    MostrarComoIframe = e.MostrarComoIframe,
                    UrlFormulario = e.UrlFormulario,
                    EstaVigente = e.Publicado && e.FechaInicio <= ahora && e.FechaFin >= ahora
                })
                .ToList();

            return View(listado);
        }

        [HttpGet]
        [FiltroAdministrador]
        public ActionResult Crear()
        {
            var vm = new EvaluacionDocenteFormularioVM
            {
                FechaInicio = DateTime.Now,
                FechaFin = DateTime.Now.AddDays(7),
                MostrarComoIframe = true,
                Publicado = false
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [FiltroAdministrador]
        public ActionResult Crear(EvaluacionDocenteFormularioVM vm)
        {
            Normalizar(vm);
            Validar(vm);

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var entity = new EvaluacionDocente();
            ActualizarEntidadDesdeFormulario(vm, entity);
            entity.CreadoPorId = ObtenerUsuarioActual();
            entity.FechaCreacion = DateTime.Now;

            db.EvaluacionDocente.Add(entity);
            db.SaveChanges();

            TempData["EvaluacionMensaje"] = "La evaluacion se registro correctamente.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        [FiltroAdministrador]
        public ActionResult Editar(int id)
        {
            var entity = db.EvaluacionDocente.FirstOrDefault(e => e.Id == id);
            if (entity == null)
            {
                return HttpNotFound();
            }

            var vm = MapearFormulario(entity);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [FiltroAdministrador]
        public ActionResult Editar(EvaluacionDocenteFormularioVM vm)
        {
            Normalizar(vm);
            Validar(vm);

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var entity = db.EvaluacionDocente.FirstOrDefault(e => e.Id == vm.Id);
            if (entity == null)
            {
                return HttpNotFound();
            }

            ActualizarEntidadDesdeFormulario(vm, entity);
            entity.ModificadoPorId = ObtenerUsuarioActual();
            entity.FechaModificacion = DateTime.Now;

            db.SaveChanges();

            TempData["EvaluacionMensaje"] = "La evaluacion se actualizo correctamente.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [FiltroAdministrador]
        public ActionResult CambiarPublicacion(int id)
        {
            var entity = db.EvaluacionDocente.FirstOrDefault(e => e.Id == id);
            if (entity == null)
            {
                return HttpNotFound();
            }

            entity.Publicado = !entity.Publicado;
            entity.ModificadoPorId = ObtenerUsuarioActual();
            entity.FechaModificacion = DateTime.Now;

            db.SaveChanges();

            TempData["EvaluacionMensaje"] = entity.Publicado
                ? "La evaluacion se publico."
                : "La evaluacion se despublico.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [FiltroAdministrador]
        public ActionResult Eliminar(int id)
        {
            var entity = db.EvaluacionDocente.FirstOrDefault(e => e.Id == id);
            if (entity == null)
            {
                return HttpNotFound();
            }

            db.EvaluacionDocente.Remove(entity);
            db.SaveChanges();

            TempData["EvaluacionMensaje"] = "La evaluacion se elimino.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        [FiltroAdministrador]
        public ActionResult Detalle(int id)
        {
            var entity = db.EvaluacionDocente.FirstOrDefault(e => e.Id == id);
            if (entity == null)
            {
                return HttpNotFound();
            }

            var vm = new EvaluacionDocenteDetalleVM
            {
                Id = entity.Id,
                Titulo = entity.Titulo,
                Descripcion = entity.Descripcion,
                UrlFormulario = entity.UrlFormulario,
                UrlEmbed = ConstruirUrlEmbed(entity.UrlFormulario),
                MostrarComoIframe = entity.MostrarComoIframe,
                FechaInicio = entity.FechaInicio,
                FechaFin = entity.FechaFin,
                Publicado = entity.Publicado
            };

            return View(vm);
        }

        [HttpGet]
        [FiltroEstudiante]
        public ActionResult Responder()
        {
            var ahora = DateTime.Now;

            var entity = db.EvaluacionDocente
                .Where(e => e.Publicado && e.FechaInicio <= ahora && e.FechaFin >= ahora)
                .OrderBy(e => e.FechaFin)
                .FirstOrDefault();

            if (entity == null)
            {
                return View(new EvaluacionDocenteEstudianteVM
                {
                    HayFormularioActivo = false
                });
            }

            var vm = new EvaluacionDocenteEstudianteVM
            {
                HayFormularioActivo = true,
                Titulo = entity.Titulo,
                Descripcion = entity.Descripcion,
                UrlFormulario = entity.UrlFormulario,
                UrlEmbed = ConstruirUrlEmbed(entity.UrlFormulario),
                MostrarComoIframe = entity.MostrarComoIframe,
                FechaFin = entity.FechaFin
            };

            return View(vm);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Helpers

        private void Normalizar(EvaluacionDocenteFormularioVM vm)
        {
            if (vm == null)
            {
                return;
            }

            vm.Titulo = vm.Titulo?.Trim();
            vm.Descripcion = vm.Descripcion?.Trim();
            vm.UrlFormulario = vm.UrlFormulario?.Trim();
        }

        private void Validar(EvaluacionDocenteFormularioVM vm)
        {
            if (vm == null)
            {
                ModelState.AddModelError(string.Empty, "No se recibieron datos.");
                return;
            }

            if (vm.FechaFin < vm.FechaInicio)
            {
                ModelState.AddModelError("FechaFin", "La fecha de finalizacion debe ser mayor o igual a la fecha de inicio.");
            }

            if (!EsUrlValida(vm.UrlFormulario))
            {
                ModelState.AddModelError("UrlFormulario", "Ingrese una URL valida que inicie con http o https.");
            }
        }

        private static bool EsUrlValida(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return false;
            }

            return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
                   && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }

        private void ActualizarEntidadDesdeFormulario(EvaluacionDocenteFormularioVM vm, EvaluacionDocente entity)
        {
            entity.Titulo = vm.Titulo;
            entity.Descripcion = vm.Descripcion;
            entity.UrlFormulario = vm.UrlFormulario;
            entity.FechaInicio = vm.FechaInicio;
            entity.FechaFin = vm.FechaFin;
            entity.Publicado = vm.Publicado;
            entity.MostrarComoIframe = vm.MostrarComoIframe;
        }

        private EvaluacionDocenteFormularioVM MapearFormulario(EvaluacionDocente entity)
        {
            return new EvaluacionDocenteFormularioVM
            {
                Id = entity.Id,
                Titulo = entity.Titulo,
                Descripcion = entity.Descripcion,
                UrlFormulario = entity.UrlFormulario,
                FechaInicio = entity.FechaInicio,
                FechaFin = entity.FechaFin,
                Publicado = entity.Publicado,
                MostrarComoIframe = entity.MostrarComoIframe
            };
        }

        private static string ConstruirUrlEmbed(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return string.Empty;
            }

            var limpio = url.Trim();

            if (limpio.Contains("embedded=true"))
            {
                return limpio;
            }

            return limpio.Contains("?")
                ? $"{limpio}&embedded=true"
                : $"{limpio}?embedded=true";
        }

        private int ObtenerUsuarioActual()
        {
            return Convert.ToInt32(Session["Id"]);
        }

        #endregion
    }
}
