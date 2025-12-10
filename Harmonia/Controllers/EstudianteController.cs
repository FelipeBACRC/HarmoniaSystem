using Harmonia.EF;
using Harmonia.Models;
using Harmonia.Models.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Harmonia.Controllers
{
    public class EstudianteController : Controller
    {
        [HttpGet]
        [FiltroEstudiante]
        public ActionResult MisCursosEstudiante()
        {
            int idEstudiante = (int)Session["IdUsuario"];

            using (var dbContext = new HarmoniaDBEntities())
            {
                var cursos = dbContext.Matricula
                    .Where(m => m.EstudianteId == idEstudiante)
                    .Select(m => new CursoModel
                    {
                        Id = m.Curso.Id,
                        Nombre = m.Curso.Nombre,
                        RequiereInstrumento = m.Curso.RequiereInstrumento,
                        ProfesorId = m.Curso.ProfesorId,
                        TotalEstudiantes = m.Curso.Matricula.Count(),
                        ImagenRuta = m.Curso.ImagenRuta,

                        Profesor = new UsuarioModel
                        {
                            Id = m.Curso.Usuario.Id,
                            Nombre = m.Curso.Usuario.Nombre,
                            Apellido = m.Curso.Usuario.Apellido,
                            Email = m.Curso.Usuario.Email,
                            Telefono = m.Curso.Usuario.Telefono,
                            Direccion = m.Curso.Usuario.Direccion,
                            RolId = m.Curso.Usuario.RolId,
                            Rol = new RolModel
                            {
                                Id = m.Curso.Usuario.Rol.Id,
                                Nombre = m.Curso.Usuario.Rol.Nombre,
                                Descripcion = m.Curso.Usuario.Rol.Descripcion
                            }
                        },

                        Horarios = m.Curso.Horario.Select(h => new HorarioInputVM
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
                    .ToList() 
                    .GroupBy(c => c.Id) 
                    .Select(g => g.First()) 
                    .ToList();

                return View(cursos);
            }


        }

        [HttpGet]
        [FiltroEstudiante]
        public ActionResult CursoInformacionEstudiante(int id, int clase = 1)
        {
            int idEstudiante = (int)Session["IdUsuario"];

            using (var db = new HarmoniaDBEntities())
            {
                // 🔹 Obtener matrícula y datos del curso
                var matricula = db.Matricula
                    .Where(m => m.CursoId == id && m.EstudianteId == idEstudiante)
                    .Select(m => new CursoEstudianteVM
                    {
                        CursoId = m.Curso.Id,
                        NombreCurso = m.Curso.Nombre,
                        Profesor = m.Curso.Usuario.Nombre + " " + m.Curso.Usuario.Apellido,
                        FechaMatricula = m.FechaMatricula,
                        Dia = m.Horario.DiaSemana.NombreDia,
                        HorarioDescripcion = m.Horario.HorarioCurso.Horario
                    })
                    .FirstOrDefault();

                if (matricula == null)
                    return HttpNotFound("No se encontró la matrícula.");

                // 🔹 Cargar el trabajo de clase asignado
                var trabajo = db.TrabajoClase
                    .Where(t => t.CursoId == id && t.NumeroClase == clase)
                    .Select(t => new TrabajoClaseVM
                    {
                        Id = t.Id,
                        Titulo = t.Titulo,
                        Descripcion = t.Descripcion,
                        ArchivoRuta = t.ArchivoRuta,
                        FechaEntrega = (DateTime)t.FechaEntrega,
                    })
                    .FirstOrDefault();

                matricula.TrabajoClase = trabajo;

                // 🔹 Ver si el estudiante ya entregó algo
                if (trabajo != null)
                {
                    var entrega = db.EntregaEstudiante
                        .Where(e => e.TrabajoId == trabajo.Id && e.EstudianteId == idEstudiante)
                        .Select(e => new EntregaEstudianteVM
                        {
                            Id = e.Id,
                            ArchivoRuta = e.ArchivoRuta,
                            FechaEntrega = e.FechaEntrega
                        })
                        .FirstOrDefault();

                    matricula.EntregaEstudiante = entrega;
                }

                // 🔹 Obtener el Id de la matrícula
                var matriculaId = db.Matricula
                    .Where(m => m.CursoId == id && m.EstudianteId == idEstudiante)
                    .Select(m => m.Id)
                    .FirstOrDefault();

                // 🔹 Asistencia actual
                var asistenciaActual = db.Asistencia
                    .Where(a => a.EstudianteId == idEstudiante
                                && a.Horario.CursoId == id
                                && a.NumeroClase == clase)
                    .Select(a => a.EstadoAsistencia.NombreEstado) // asumir que Estado es una relación a EstadoAsistencia
                    .FirstOrDefault();

                matricula.EstadoAsistencia = asistenciaActual ?? "No registrado";

                // 🔹 Detalle completo de asistencia
                var detalleAsistencia = db.Asistencia
                    .Where(a => a.EstudianteId == idEstudiante && a.Horario.CursoId == id)
                    .Select(a => new AsistenciaDetalleVM
                    {
                        NumeroClase = a.NumeroClase,
                        Estado = a.EstadoAsistencia.NombreEstado
                    })
                    .ToList();

                matricula.DetalleAsistencia = detalleAsistencia;


                matricula.DetalleAsistencia = detalleAsistencia;


                matricula.DetalleAsistencia = detalleAsistencia;

                ViewBag.NumeroClase = clase;

                return View(matricula);
            }
        }


        
        [HttpPost]
        [FiltroEstudiante]
        public ActionResult SubirEntrega(int trabajoId, HttpPostedFileBase archivo)
        {
            int idEstudiante = (int)Session["IdUsuario"];

            if (archivo != null && archivo.ContentLength > 0)
            {
                string fileName = Path.GetFileName(archivo.FileName);
                string path = Path.Combine(Server.MapPath("~/EntregaEstudiante/"), fileName);
                archivo.SaveAs(path);

                using (var db = new HarmoniaDBEntities())
                {
                    var entrega = new EntregaEstudiante
                    {
                        TrabajoId = trabajoId,
                        EstudianteId = idEstudiante,
                        ArchivoRuta = "~/EntregaEstudiante/" + fileName,
                        FechaEntrega = DateTime.Now
                    };

                    db.EntregaEstudiante.Add(entrega);
                    db.SaveChanges();
                }

                TempData["Mensaje"] = "Archivo subido correctamente.";
            }
            else
            {
                TempData["Error"] = "Debe seleccionar un archivo.";
            }

            using (var db = new HarmoniaDBEntities())
            {
                var trabajo = db.TrabajoClase.Find(trabajoId);
                if (trabajo == null)
                    return RedirectToAction("Index", "Estudiante"); // Fallback si no existe

                return RedirectToAction("CursoInformacionEstudiante", new { id = trabajo.CursoId, clase = trabajo.NumeroClase });
            }

        }
        [HttpGet]
        [FiltroEstudiante] // usa el filtro que aplique para estudiantes
        public ActionResult MisCalificaciones(int id)
        {
            using (var db = new HarmoniaDBEntities())
            {
                // Obtener la información del curso
                var curso = db.Curso
                    .Where(c => c.Id == id)
                    .Select(c => new CursoModel
                    {
                        Id = c.Id,
                        Nombre = c.Nombre,
                        Profesor = new UsuarioModel
                        {
                            Id = c.Usuario.Id,
                            Nombre = c.Usuario.Nombre,
                            Apellido = c.Usuario.Apellido
                            
                        }
                    })
                    .FirstOrDefault();

                if (curso == null)
                    return HttpNotFound();

                int idEstudiante = (int)Session["IdUsuario"];

                // Obtener calificaciones del estudiante en ese curso
                var calificaciones = db.Calificacion
                    .Where(c => c.CursoId == id && c.EstudianteId == idEstudiante)
                    .Select(c => new CalificacionModel
                    {
                        Id = c.Id,
                        EstudianteId = c.EstudianteId,
                        CursoId = c.CursoId,
                        Nota = c.Nota,
                        Retroalimentacion = c.Retroalimentacion,
                        Estado = c.Estado
                    })
                    .ToList();

                var viewModel = new CalificacionViewModel
                {
                    Curso = curso,
                    Calificaciones = calificaciones
                };

                return View(viewModel); // 🔹 Esto mostrará tu vista MisCalificaciones.cshtml
            }
        }





    }



}





