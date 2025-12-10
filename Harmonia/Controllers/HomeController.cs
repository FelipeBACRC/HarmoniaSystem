using Harmonia.EF;
using Harmonia.Models;
using Harmonia.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web.Mvc;

namespace Harmonia.Controllers
{
    public class HomeController : Controller
    {
 
        [HttpGet]
        public ActionResult Index()
        {
            if (Session["IdUsuario"] != null)
            {
                return RedirectToAction("Principal", "Home");
            }

            return View(new Autenticacion());
        }

        [HttpPost]
        public ActionResult Index(Autenticacion autenticacion)
        {
            using (var dbContext = new HarmoniaDBEntities())
            {
                var result = dbContext.Usuario.FirstOrDefault(u =>
                    u.Email == autenticacion.Correo &&
                    u.Contrasena == autenticacion.Contrasenna &&
                    u.EstadoUsuario == true);

                if (result != null)
                {
                    Session["Id"] = result.Id;
                    Session["Nombre"] = result.Nombre;
                    Session["Apellido"] = result.Apellido;
                    Session["Email"] = result.Email;
                    Session["IdRol"] = result.RolId;
                    Session["IdUsuario"] = result.Id;

                    Session["Usuario"] = new Harmonia.Models.UsuarioModel
                    {
                        Id = result.Id,
                        Nombre = result.Nombre,
                        Apellido = result.Apellido,
                        Email = result.Email,
                        Telefono = result.Telefono,
                        Direccion = result.Direccion,
                        RolId = result.RolId,
                        EstadoUsuario = true
                    };

                    return RedirectToAction("Principal", "Home");
                }

                ViewBag.Mensaje = "No se pudo validar su información";
                return View();
            }
        }

        public ActionResult Nosotros() => View();
        public ActionResult Contacto() => View();
        public ActionResult Canto() => View();
        public ActionResult TeoriaMusical() => View();
        public ActionResult HistoriaMusica() => View();

        [HttpGet]
        public ActionResult RecuperarContrasena()
        {
            return View();
        }

        [HttpPost]
        public ActionResult RecuperarContrasena(Autenticacion autenticacion)
        {
            using (var dbContext = new HarmoniaDBEntities())
            {
                var result = dbContext.Usuario.FirstOrDefault(u => u.Email == autenticacion.Correo);

                if (result != null)
                {
                    string contrasenaGenerada = GenerarContrasenaAleatoria();
                    result.Contrasena = contrasenaGenerada;
                    dbContext.SaveChanges();

                    EnviarCorreoContrasena(autenticacion.Correo, contrasenaGenerada);

                    TempData["RecuperarExitoso"] = true;
                    return RedirectToAction("RecuperarContrasena");
                }

                ViewBag.Mensaje = "No se pudo recuperar su información";
                return View();
            }
        }

        [FiltroSesion]
        [HttpGet]
        public ActionResult Principal()
        {
            int idUsuario = Convert.ToInt32(Session["IdUsuario"]);
            int idRol = Convert.ToInt32(Session["IdRol"]);

            DashboardModel model = new DashboardModel();

            switch (idRol)
            {
                case 1:
                    model.Admin = BuildAdminVM();
                    break;
                case 2:
                    model.Estudiante = BuildEstudianteVM(idUsuario);
                    break;
                case 3:
                    model.Profesor = BuildProfesorVM(idUsuario);
                    
                    break;
            }

            model.IdRol = idRol;

            return View(model);
        }

        public ActionResult CerrarSesion()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }

        private string GenerarContrasenaAleatoria(int longitud = 8)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, longitud)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private void EnviarCorreoContrasena(string destino, string contrasena)
        {
            var from = new MailAddress("afba.2599@gmail.com", "Charlenne Stewart Academy");
            var to = new MailAddress(destino);
            const string fromPassword = "srvo fhxo rowp ctsm";

            const string subject = "🔑 Recuperación de Contraseña - Charlenne Stewart Academy";

            string body = $@"
                <html><body>
                <h2>Recuperación de contraseña</h2>
                <p>Su nueva contraseña es:</p>
                <h3>{contrasena}</h3>
                </body></html>";

            var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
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

        private DashboardAdminVM BuildAdminVM()
        {
            using (var db = new HarmoniaDBEntities())
            {
                // ====================
                // Datos generales
                // ====================
                int totalEstudiantes = db.Usuario.Count(u => u.RolId == 2);
                int totalProfesores = db.Usuario.Count(u => u.RolId == 3);
                int cursosActivos = db.Curso.Count(c => c.Activo);

                var labelsNiveles = new List<string>
        {
            "Requieren Instrumento",
            "No requieren instrumento"
        };

                var dataNiveles = new List<int>
        {
            db.Curso.Count(c => c.RequiereInstrumento == true),
            db.Curso.Count(c => c.RequiereInstrumento == false)
        };

                var cursosPromediosQuery = db.Curso
                    .Select(c => new
                    {
                        c.Nombre,
                        Prom = db.Calificacion
                            .Where(x => x.CursoId == c.Id)
                            .Select(x => (decimal?)x.Nota)
                            .Average() ?? 0
                    })
                    .ToList();

                var cursosLabels = cursosPromediosQuery.Select(x => x.Nombre).ToList();
                var cursosPromedios = cursosPromediosQuery.Select(x => x.Prom).ToList();

                int totalClases = db.Asistencia.Select(a => a.NumeroClase).Distinct().Count();

                var asistenciasLabels = Enumerable.Range(1, totalClases)
                    .Select(n => $"Clase {n}").ToList();

                var asistenciasData = new List<int>();
                for (int i = 1; i <= totalClases; i++)
                {
                    int totalAsistencias = db.Asistencia.Count(a => a.NumeroClase == i);
                    asistenciasData.Add(totalAsistencias);
                }

                return new DashboardAdminVM
                {
                    TotalEstudiantes = totalEstudiantes,
                    TotalProfesores = totalProfesores,
                    CursosActivos = cursosActivos,
                    PromedioGeneral = cursosPromedios.Any() ? cursosPromedios.Average() : 0,

                    LabelsNiveles = labelsNiveles,
                    DataNiveles = dataNiveles,

                    CursosLabels = cursosLabels,
                    CursosPromedios = cursosPromedios,

                    AsistenciasLabels = asistenciasLabels,
                    AsistenciasData = asistenciasData
                };
            }
        }





        private DashboardProfesorVM BuildProfesorVM(int idProfesor)
        {
            using (var db = new HarmoniaDBEntities())
            {

                var cursos = db.Curso.Where(c => c.ProfesorId == idProfesor).ToList();
                var cursoIds = cursos.Select(c => c.Id).ToList();

                int totalCursos = cursos.Count;
                int totalEstudiantes = db.Matricula.Count(m => cursoIds.Contains(m.CursoId));

                decimal promedioGeneral = db.Calificacion
                    .Where(c => cursoIds.Contains(c.CursoId))
                    .Select(c => (decimal?)c.Nota)
                    .Average() ?? 0;


                var promedios = cursos
                    .Select(c => new
                    {
                        c.Nombre,
                        Prom = db.Calificacion
                            .Where(x => x.CursoId == c.Id)
                            .Select(x => (decimal?)x.Nota)
                            .Average() ?? 0
                    })
                    .ToList();

                var cursosLabels = promedios.Select(x => x.Nombre).ToList();
                var cursosPromedios = promedios.Select(x => x.Prom).ToList();

                var asistenciasQuery = db.Asistencia
                    .Where(a => cursoIds.Contains(a.Horario.CursoId))
                    .GroupBy(a => a.Horario.Id)
                    .Select(g => new { Grupo = "Grupo " + g.Key, Total = g.Count() })
                    .ToList();

               

                return new DashboardProfesorVM
                {
                    NombreProfesor = db.Usuario.Find(idProfesor)?.Nombre ?? "",

                    TotalCursos = totalCursos,
                    TotalEstudiantes = totalEstudiantes,
                    PromedioGeneral = promedioGeneral,

                    CursosLabels = cursosLabels,
                    CursosPromedios = cursosPromedios,

                  
                };
            }
        }


        private DashboardEstudianteVM BuildEstudianteVM(int idEstudiante)
        {
            using (var db = new HarmoniaDBEntities())
            {

                decimal promedioGeneral = db.Calificacion
                    .Where(c => c.EstudianteId == idEstudiante)
                    .Select(c => (decimal?)c.Nota)
                    .Average() ?? 0;

                int totalAsistencias = db.Asistencia.Count(a => a.EstudianteId == idEstudiante);
                int asistenciasAprobadas = db.Asistencia.Count(a => a.EstudianteId == idEstudiante && a.EstadoId == 1);

                int porcentajeAsistencia = totalAsistencias == 0
                    ? 0
                    : (int)((asistenciasAprobadas * 100.0) / totalAsistencias);

                var notas = db.Calificacion
                    .Where(c => c.EstudianteId == idEstudiante)
                    .OrderBy(c => c.Id)
                    .ToList();

                var labelsNotas = notas.Select(n => "Eval " + n.Id).ToList();
                var dataNotas = notas.Select(n => (decimal)n.Nota).ToList();

                var materias = notas
                    .GroupBy(n => n.Curso.Nombre)
                    .Select(g => new
                    {
                        Materia = g.Key,
                        Prom = g.Average(x => x.Nota) 
                    })
                    .ToList();

                var materiasLabels = materias.Select(m => m.Materia).ToList();
                var materiasPromedios = materias.Select(m => (decimal)m.Prom).ToList(); 

                int aprobadas = notas.Count(n => n.Nota >= 70);
                int reprobadas = notas.Count(n => n.Nota < 70);

                return new DashboardEstudianteVM
                {
                    NombreEstudiante = db.Usuario.Find(idEstudiante)?.Nombre ?? "",
                    PromedioGeneral = promedioGeneral,
                    PorcentajeAsistencia = porcentajeAsistencia,

                    LabelsEvolucionNotas = labelsNotas,
                    DataEvolucionNotas = dataNotas,

                    MateriasLabels = materiasLabels,
                    MateriasPromedios = materiasPromedios,

                    CantAprobadas = aprobadas,
                    CantReprobadas = reprobadas
                };
            }
        }

    }
}
