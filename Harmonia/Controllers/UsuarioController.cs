using Harmonia.EF;
using Harmonia.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web.Mvc;

namespace Harmonia.Controllers
{
    public class UsuarioController : Controller
    {

        [HttpGet]
        public ActionResult Registro()
        {
            using (var dbContext = new HarmoniaDBEntities())
            {
                var rol = dbContext.Rol.ToList();
                ViewBag.Rol = new SelectList(rol, "Id", "Nombre");

                return View();
            }

        }

        [HttpPost]
        public ActionResult Registro(Autenticacion autenticacion)
        {
            using (var dbContext = new HarmoniaDBEntities())
            {

                var usuarioExistente = dbContext.Usuario
                .FirstOrDefault(u => u.Email == autenticacion.Correo);

                if (usuarioExistente != null)
                {
                    ViewBag.Mensaje = "Ya existe un usuario registrado con ese correo.";
                    var rol = dbContext.Rol.ToList();
                    ViewBag.Rol = new SelectList(rol, "Id", "Nombre");
                    return View(autenticacion); 
                }

                string contrasenaGenerada = GenerarContrasenaAleatoria();


                var usuario = new Usuario
                {
                    Nombre = autenticacion.Nombre,
                    Apellido = autenticacion.Apellido,
                    Email = autenticacion.Correo,
                    Direccion = autenticacion.Direccion,
                    Telefono = autenticacion.Telefono,
                    Contrasena = contrasenaGenerada,
                    RolId = autenticacion.RolId,
                    EstadoUsuario = true
                };

                dbContext.Usuario.Add(usuario);
                var result = dbContext.SaveChanges();


                if (result > 0)
                {
                    EnviarCorreoContrasena(usuario.Email, usuario.Nombre, contrasenaGenerada);

                    TempData["RegistroExitoso"] = true;
                    return RedirectToAction("Registro");
                }

                ViewBag.Mensaje = "No se pudo registrar su información";
                return View();

            }
        }


        public ActionResult AdministracionUsuario()
        {
            using (var dbContext = new HarmoniaDBEntities())
            {
                List<Usuario> usuarios = dbContext.Usuario.Include("Rol").ToList();
                return View(usuarios);
            }
        }

        [HttpGet]
        public ActionResult EditarUsuario(int id)
        {
            using (var dbContext = new HarmoniaDBEntities())
            {
                var usuario = dbContext.Usuario.Find(id);
                if (usuario == null)
                    return HttpNotFound();

                var autenticacion = new Autenticacion
                {
                    Id = usuario.Id,
                    Nombre = usuario.Nombre,
                    Apellido = usuario.Apellido,
                    Correo = usuario.Email,
                    Direccion = usuario.Direccion,
                    Telefono = usuario.Telefono,
                    Contrasenna = usuario.Contrasena,
                    RolId = usuario.RolId,
                    EstadoUsuario = usuario.EstadoUsuario
                };

                ViewBag.Rol = new SelectList(dbContext.Rol.ToList(), "Id", "Nombre", usuario.RolId);
                ModelState.Clear();


                return View("EditarUsuario", autenticacion);
            }
        }

        [HttpPost]
        public ActionResult EditarUsuario(Autenticacion autenticacion)
        {
            using (var dbContext = new HarmoniaDBEntities())
            {
                var usuario = dbContext.Usuario.Find(autenticacion.Id);
                if (usuario == null)
                    return HttpNotFound();

                usuario.Nombre = autenticacion.Nombre;
                usuario.Apellido = autenticacion.Apellido;
                usuario.Email = autenticacion.Correo;
                usuario.Direccion = autenticacion.Direccion;
                usuario.Telefono = autenticacion.Telefono;
                usuario.RolId = autenticacion.RolId;
                usuario.EstadoUsuario = autenticacion.EstadoUsuario;
                
                dbContext.SaveChanges();
                
            }

            TempData["EditarUsuario"] = true;
            return RedirectToAction("EditarUsuario");
        }

        [HttpGet]
        public ActionResult EditarPerfil()
        {
            int usuarioId = (int)Session["Id"]; // o como guardes el Id del usuario logueado
            using (var dbContext = new HarmoniaDBEntities())
            {
                var usuario = dbContext.Usuario.Find(usuarioId);
                if (usuario == null)
                    return HttpNotFound();

                var autenticacion = new Autenticacion
                {
                    Id = usuario.Id,
                    Nombre = usuario.Nombre,
                    Apellido = usuario.Apellido,
                    Correo = usuario.Email,
                    Direccion = usuario.Direccion,
                    Telefono = usuario.Telefono,
                    Contrasenna = usuario.Contrasena
                };

                return View("EditarPerfil", autenticacion);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditarPerfil(Autenticacion autenticacion)
        {
            using (var dbContext = new HarmoniaDBEntities())
            {
                var usuario = dbContext.Usuario.Find(autenticacion.Id);
                if (usuario == null)
                    return HttpNotFound();

                usuario.Nombre = autenticacion.Nombre;
                usuario.Apellido = autenticacion.Apellido;
                usuario.Email = autenticacion.Correo;
                usuario.Direccion = autenticacion.Direccion;
                usuario.Telefono = autenticacion.Telefono;

                dbContext.SaveChanges();
            }

            TempData["PerfilEditado"] = true;
            return RedirectToAction("EditarPerfil");
        }

        [HttpGet]
        public ActionResult CambiarContrasena()
        {
            
            int usuarioId = Convert.ToInt32(Session["Id"]);

            var model = new CambioContrasenaModel
            {
                Id = usuarioId
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CambiarContrasena(CambioContrasenaModel model)
{
    if (!ModelState.IsValid)
    {
        TempData["ContrasenaError"] = "Revise los campos del formulario.";
        return View(model);
    }

    using (var db = new HarmoniaDBEntities())
    {
        var usuario = db.Usuario.Find(model.Id);
        if (usuario == null)
        {
            TempData["ContrasenaError"] = "Usuario no encontrado.";
            return View(model);
        }

        if (usuario.Contrasena != model.ContrasenaActual)
        {
            TempData["ContrasenaError"] = "La contraseña actual es incorrecta.";
            return View(model);
        }

        usuario.Contrasena = model.NuevaContrasena;
        db.SaveChanges();
        TempData["ContrasenaExitosa"] = true;
    }

    return RedirectToAction("CambiarContrasena");
}



        private string GenerarContrasenaAleatoria(int longitud = 8)
        {
            const string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(caracteres, longitud)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private void EnviarCorreoContrasena(string destino, string nombre, string contrasena)
        {
            var from = new MailAddress("afba.2599@gmail.com", "Charlenne Stewart Academy");
            var to = new MailAddress(destino);
            const string fromPassword = "srvo fhxo rowp ctsm"; 
            const string subject = "🎶 Bienvenido a Charlenne Stewart Academy";

            string body = $@"
    <html>
    <head>
      <style>
        body {{
          font-family: Arial, sans-serif;
          background-color: #f8f9fa;
          color: #333;
          line-height: 1.6;
        }}
        .container {{
          max-width: 600px;
          margin: 20px auto;
          padding: 20px;
          background: #ffffff;
          border-radius: 10px;
          box-shadow: 0 4px 8px rgba(0,0,0,0.1);
        }}
        .header {{
          text-align: center;
          padding: 10px;
          border-bottom: 2px solid #4CAF50;
        }}
        .header h1 {{
          color: #4CAF50;
          font-size: 24px;
          margin: 0;
        }}
        .content {{
          margin-top: 20px;
        }}
        .content p {{
          font-size: 16px;
        }}
        .highlight {{
          font-weight: bold;
          color: #4CAF50;
        }}
        .password-box {{
          display: inline-block;
          padding: 10px 15px;
          background: #f1f1f1;
          border-radius: 5px;
          font-weight: bold;
          font-size: 18px;
          letter-spacing: 1px;
          margin: 10px 0;
        }}
        .footer {{
          margin-top: 30px;
          text-align: center;
          font-size: 14px;
          color: #777;
        }}
      </style>
    </head>
    <body>
      <div class='container'>
        <div class='header'>
          <h1>🎶 Bienvenido a Charlenne Stewart Academy</h1>
        </div>
        <div class='content'>
          <p>Hola <span class='highlight'>{nombre}</span>,</p>
          <p>Tu cuenta con el correo <span class='highlight'>{destino}</span> ha sido creada exitosamente.</p>
          <p>Tu contraseña temporal es:</p>
          <div class='password-box'>{contrasena}</div>
          <p>⚠️ Por favor cámbiala al iniciar sesión para mantener tu cuenta segura.</p>
        </div>
        <div class='footer'>
          <p>© {DateTime.Now.Year} Charlenne Stewart Academy - Todos los derechos reservados.</p>
        </div>
      </div>
    </body>
    </html>
    ";

            var smtp = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(from.Address, fromPassword)
            };

            using (var message = new MailMessage(from, to)
            {
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            })
            {
                smtp.Send(message);
            }
        }

    }
}