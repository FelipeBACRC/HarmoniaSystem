using Harmonia.EF;
using Harmonia.Models;
using Harmonia.Models.Security;
using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Harmonia.Controllers
{
    public class MetodoPagoController : Controller
    {
        private HarmoniaDBEntities db = new HarmoniaDBEntities();

        [FiltroSesion]
        [HttpGet]
        public ActionResult MetodoPagoView()
        {
            var metodos = db.MetodoPago
                            .Where(m => m.Activo)
                            .Select(m => new MetodoPagoModel
                            {
                                Id = m.Id,
                                Nombre = m.Nombre,
                                Descripcion = m.Descripcion,
                                Imagen = m.ImagenUrl
                            }).ToList();

            return View(metodos);
        }

        [FiltroSesion]
        [HttpGet]
        public ActionResult AdministrarMetodoPago()
        {
            var metodos = db.MetodoPago
                            .Select(m => new MetodoPagoModel
                            {
                                Id = m.Id,
                                Nombre = m.Nombre,
                                Descripcion = m.Descripcion,
                                Activo = m.Activo,
                                Imagen = m.ImagenUrl
                            }).ToList();

            return View(metodos);
        }

        [FiltroSesion]
        [HttpGet]
        public ActionResult CrearMetodoPago()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CrearMetodoPago(MetodoPagoModel model, HttpPostedFileBase ImagenFile)
        {
            if (!ModelState.IsValid)
                return View(model);

            string rutaImagen = null;

            if (ImagenFile != null && ImagenFile.ContentLength > 0)
            {
                string nombreArchivo = Guid.NewGuid() + Path.GetExtension(ImagenFile.FileName);
                string carpeta = Server.MapPath("~/Images/MetodosPago/");
                Directory.CreateDirectory(carpeta);
                string rutaCompleta = Path.Combine(carpeta, nombreArchivo);
                ImagenFile.SaveAs(rutaCompleta);

                rutaImagen = "/Images/MetodosPago/" + nombreArchivo;
            }

            var entity = new MetodoPago
            {
                Nombre = model.Nombre,
                Descripcion = model.Descripcion,
                Activo = model.Activo,
                ImagenUrl = rutaImagen
            };

            db.MetodoPago.Add(entity);
            db.SaveChanges();

            return RedirectToAction("AdministrarMetodoPago");
        }

        [FiltroSesion]
        [HttpGet]
        public ActionResult EditarMetodoPago(int id)
        {
            var m = db.MetodoPago.FirstOrDefault(x => x.Id == id);

            if (m == null)
                return HttpNotFound();

            var model = new MetodoPagoModel
            {
                Id = m.Id,
                Nombre = m.Nombre,
                Descripcion = m.Descripcion,
                Activo = m.Activo,
                Imagen = m.ImagenUrl
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditarMetodoPago(MetodoPagoModel model, HttpPostedFileBase ImagenFile)
        {
            if (!ModelState.IsValid)
                return View(model);

            var m = db.MetodoPago.FirstOrDefault(x => x.Id == model.Id);

            if (m == null)
                return HttpNotFound();

            m.Nombre = model.Nombre;
            m.Descripcion = model.Descripcion;
            m.Activo = model.Activo;

            if (ImagenFile != null && ImagenFile.ContentLength > 0)
            {
                string nombreArchivo = Guid.NewGuid() + Path.GetExtension(ImagenFile.FileName);
                string carpeta = Server.MapPath("~/Images/MetodosPago/");
                Directory.CreateDirectory(carpeta);
                string rutaCompleta = Path.Combine(carpeta, nombreArchivo);
                ImagenFile.SaveAs(rutaCompleta);

                m.ImagenUrl = "/Images/MetodosPago/" + nombreArchivo;
            }

            db.SaveChanges();
            return RedirectToAction("AdministrarMetodoPago");
        }

        [FiltroSesion]
        [HttpGet]
        public ActionResult ToggleStatus(int id)
        {
            var m = db.MetodoPago.FirstOrDefault(x => x.Id == id);
            if (m == null) return HttpNotFound();

            m.Activo = !m.Activo;
            db.SaveChanges();

            return RedirectToAction("AdministrarMetodoPago");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
