using Harmonia.EF;
using Harmonia.Models;
using Harmonia.Models.Security;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using static Harmonia.Models.CursoModel;

namespace Harmonia.Controllers
    {
        public class GestionAcademicaController : Controller
        {

            [HttpGet]
            public ActionResult Gestion()
            {
                using (var db = new HarmoniaDBEntities())
                {
                    var vm = new GestionAcademica
                    {
                        Materias = db.Materia.Select(m => new MateriaModel
                        {
                            Id = m.Id,
                            Nombre = m.Nombre,
                            Descripcion = m.Descripcion,
                            Tipo = m.Tipo,
                            Activa = m.Activa
                        }).ToList(),

                        Cursos = db.Curso.Select(c => new CursoModel
                        {
                            Id = c.Id,
                            Nombre = c.Nombre,
                            ProfesorId = c.ProfesorId,
                            RequiereInstrumento = c.RequiereInstrumento,
                            ImagenRuta = c.ImagenRuta,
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
                                HoraDescripcion = h.HorarioCurso.Horario,
                                DiaNombre = h.DiaSemana.NombreDia,
                                AulaNombre = h.Aula.Nombre, 
                                Aula = new AulaModel
                                {
                                    Id = h.Aula.Id,
                                    Nombre = h.Aula.Nombre
                                }
                            }).ToList(),
                            TotalEstudiantes = db.Matricula.Count(m => m.CursoId == c.Id)
                        }).ToList()
                    };

                    return View("Gestion", vm);
                }
            }

          
            [HttpGet]
            public ActionResult CrearCurso()
            {
                using (var db = new HarmoniaDBEntities())
                {
                    var vm = new CursoModel();

      
                    vm.Profesores = db.Usuario
                            .Where(x => x.RolId == 3)
                            .Select(x => new SelectListItem
                            {
                                Value = x.Id.ToString(),
                                Text = x.Nombre + " " + x.Apellido
                            }).ToList();

                    vm.Aulas = db.Aula
                        .OrderBy(a => a.Nombre)
                        .Select(a => new SelectListItem
                        {
                            Value = a.Id.ToString(),
                            Text = a.Nombre
                        })
                        .ToList();

                 
                    vm.Estudiantes = db.Usuario
                                .Where(x => x.RolId == 2)
                                .Select(x => new SelectListItem
                                {
                                    Value = x.Id.ToString(),
                                    Text = x.Nombre + " " + x.Apellido
                                }).ToList();

  
                    vm.Dias = db.DiaSemana
                        .Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.NombreDia })
                        .ToList();

                    vm.Horas = db.HorarioCurso
                        .Select(h => new SelectListItem { Value = h.Id.ToString(), Text = h.Horario })
                        .ToList();

                
                    vm.Horarios.Add(new HorarioInputVM
                    {
                        DiaId = 1,   
                        HoraId = 1,  
                        EstudiantesSeleccionados = new List<string>()
                    });

                    return View("CrearCurso", vm);
                }
            }

            
            [HttpPost]
            [ValidateAntiForgeryToken]
            public ActionResult CrearCurso(CursoModel vm)
            {
                if (!ModelState.IsValid)
                {
                    using (var db = new HarmoniaDBEntities())
                    {
                       
                        vm.Profesores = db.Usuario
                            .Where(x => x.RolId == 3)
                            .Select(x => new SelectListItem
                            {
                                Value = x.Id.ToString(),
                                Text = x.Nombre + " " + x.Apellido
                            }).ToList();

                        vm.Aulas = db.Aula
                            .OrderBy(a => a.Nombre)
                            .Select(a => new SelectListItem
                            {
                                Value = a.Id.ToString(),
                                Text = a.Nombre
                            }).ToList();

                        vm.Estudiantes = db.Usuario
                            .Where(x => x.RolId == 2)
                            .Select(x => new SelectListItem
                            {
                                Value = x.Id.ToString(),
                                Text = x.Nombre + " " + x.Apellido
                            }).ToList();

                        vm.Dias = db.DiaSemana
                            .Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.NombreDia })
                            .ToList();

                        vm.Horas = db.HorarioCurso
                            .Select(h => new SelectListItem { Value = h.Id.ToString(), Text = h.Horario })
                            .ToList();
                    }

                    return View("CrearCurso", vm);
                }

                using (var db = new HarmoniaDBEntities())
                {
                  
                    string rutaRelativa = null;
                    if (vm.ImagenCurso != null && vm.ImagenCurso.ContentLength > 0)
                    {
                        string carpeta = Server.MapPath("~/Images/Cursos/");
                        if (!System.IO.Directory.Exists(carpeta))
                            System.IO.Directory.CreateDirectory(carpeta);

                        string nombreArchivo = System.IO.Path.GetFileName(vm.ImagenCurso.FileName);
                        string rutaFisica = System.IO.Path.Combine(carpeta, nombreArchivo);
                        vm.ImagenCurso.SaveAs(rutaFisica);
                        rutaRelativa = "/Images/Cursos/" + nombreArchivo;
                    }

                    
                    var curso = new Curso
                    {
                        Nombre = vm.Nombre,
                        ProfesorId = vm.ProfesorId,
                        RequiereInstrumento = vm.RequiereInstrumento,
                        ImagenRuta = rutaRelativa
                    };
                    db.Curso.Add(curso);
                    db.SaveChanges();

                  
                    var estudiantesMatriculados = new HashSet<int>();

                    
                    foreach (var h in vm.Horarios)
                    {
                        var horario = new Horario
                        {
                            CursoId = curso.Id,
                            DiaId = h.DiaId,
                            HoraId = h.HoraId,
                            AulaId = h.AulaId
                        };
                        db.Horario.Add(horario);

                        foreach (var estIdStr in h.EstudiantesSeleccionados.Distinct())
                        {
                            if (int.TryParse(estIdStr, out int estudianteId))
                            {
                                if (!estudiantesMatriculados.Contains(estudianteId))
                                {
                                    db.Matricula.Add(new Matricula
                                    {
                                        CursoId = curso.Id,
                                        EstudianteId = estudianteId,
                                        FechaMatricula = DateTime.Today
                                    });
                                    estudiantesMatriculados.Add(estudianteId);
                                }
                            }
                        }
                    }

                    db.SaveChanges();
                }

                TempData["msg"] = "Curso creado correctamente.";
                return RedirectToAction("Gestion");
            }


        [HttpGet]
        public ActionResult EditarCurso(int id)
        {
            using (var db = new HarmoniaDBEntities())
            {
                var curso = db.Curso
                    .Include("Usuario.Rol")
                    .Include("Horario.Aula")
                    .Include("Horario.DiaSemana")
                    .Include("Horario.HorarioCurso")
                    .FirstOrDefault(c => c.Id == id);

                if (curso == null)
                    return HttpNotFound();

                var viewModel = new CursoModel
                {
                    Id = curso.Id,
                    Nombre = curso.Nombre,
                    ProfesorId = curso.ProfesorId,
                    RequiereInstrumento = curso.RequiereInstrumento,
                    ImagenRuta = curso.ImagenRuta,
                    Activo = curso.Activo,
                    Horarios = curso.Horario.Select(h => new HorarioInputVM
                    {
                        Id = h.Id,
                        CursoId = h.CursoId,
                        DiaId = h.DiaId,
                        HoraId = h.HoraId,
                        AulaId = h.AulaId,
                        DiaNombre = h.DiaSemana.NombreDia,
                        HoraDescripcion = h.HorarioCurso.Horario,
                        AulaNombre = h.Aula.Nombre,

                        EstudiantesSeleccionados = db.Matricula
                            .Where(m => m.HorarioId == h.Id)
                            .Select(m => m.EstudianteId.ToString())
                            .ToList()
                    }).ToList(),

                    Profesores = db.Usuario
                        .Where(x => x.RolId == 3)
                        .Select(x => new SelectListItem
                        {
                            Value = x.Id.ToString(),
                            Text = x.Nombre + " " + x.Apellido
                        }).ToList(),

                    Aulas = db.Aula
                        .Select(a => new SelectListItem
                        {
                            Value = a.Id.ToString(),
                            Text = a.Nombre
                        }).ToList(),

                    Estudiantes = db.Usuario
                        .Where(x => x.RolId == 2)
                        .Select(e => new SelectListItem
                        {
                            Value = e.Id.ToString(),
                            Text = e.Nombre + " " + e.Apellido
                        }).ToList(),

                    Dias = db.DiaSemana
                        .Select(d => new SelectListItem
                        {
                            Value = d.Id.ToString(),
                            Text = d.NombreDia
                        }).ToList(),

                    Horas = db.HorarioCurso
                        .Select(h => new SelectListItem
                        {
                            Value = h.Id.ToString(),
                            Text = h.Horario
                        }).ToList()
                };

                return View("EditarCurso", viewModel);
            }
        }


        [HttpPost]
        [FiltroAdministrador]   // ← Debes tener este filtro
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        [FiltroAdministrador]
        public ActionResult EditarCurso(CursoModel model)
        {
            if (!ModelState.IsValid)
            {
                using (var db = new HarmoniaDBEntities())
                {
                    model.Profesores = db.Usuario
                        .Where(x => x.RolId == 3)
                        .Select(p => new SelectListItem
                        {
                            Value = p.Id.ToString(),
                            Text = p.Nombre + " " + p.Apellido
                        }).ToList();

                    model.Aulas = db.Aula
                        .OrderBy(a => a.Nombre)
                        .Select(a => new SelectListItem
                        {
                            Value = a.Id.ToString(),
                            Text = a.Nombre
                        }).ToList();

                    model.Estudiantes = db.Usuario
                        .Where(x => x.RolId == 2)
                        .Select(e => new SelectListItem
                        {
                            Value = e.Id.ToString(),
                            Text = e.Nombre + " " + e.Apellido
                        }).ToList();

                    model.Dias = db.DiaSemana
                        .Select(d => new SelectListItem
                        {
                            Value = d.Id.ToString(),
                            Text = d.NombreDia
                        }).ToList();

                    model.Horas = db.HorarioCurso
                        .Select(h => new SelectListItem
                        {
                            Value = h.Id.ToString(),
                            Text = h.Horario
                        }).ToList();
                }

                return View("EditarCurso", model);
            }

            using (var db = new HarmoniaDBEntities())
            {
                var curso = db.Curso.FirstOrDefault(c => c.Id == model.Id);
                if (curso == null)
                    return HttpNotFound();

                // 🔹 Actualizar datos básicos
                curso.Nombre = model.Nombre;
                curso.ProfesorId = model.ProfesorId;
                curso.RequiereInstrumento = model.RequiereInstrumento;

                // 🔹 Guardar el estado (checkbox)
                curso.Activo = model.Activo;

                // 🔹 Actualizar imagen si hay una nueva
                if (model.ImagenCurso != null && model.ImagenCurso.ContentLength > 0)
                {
                    if (!string.IsNullOrEmpty(curso.ImagenRuta))
                    {
                        string rutaAnterior = Server.MapPath(curso.ImagenRuta);
                        if (System.IO.File.Exists(rutaAnterior))
                            System.IO.File.Delete(rutaAnterior);
                    }

                    string nombreArchivo = Guid.NewGuid() + Path.GetExtension(model.ImagenCurso.FileName);
                    string carpeta = Server.MapPath("~/Images/Cursos/");
                    if (!Directory.Exists(carpeta))
                        Directory.CreateDirectory(carpeta);

                    string rutaFisica = Path.Combine(carpeta, nombreArchivo);
                    model.ImagenCurso.SaveAs(rutaFisica);
                    curso.ImagenRuta = "/Images/Cursos/" + nombreArchivo;
                    db.Entry(curso).Property(c => c.ImagenRuta).IsModified = true;
                }

                // 🔹 Reemplazar los horarios del curso
                var horariosExistentes = db.Horario.Where(h => h.CursoId == curso.Id).ToList();

                for (int i = 0; i < model.Horarios.Count; i++)
                {
                    if (i < horariosExistentes.Count)
                    {
                        // Actualiza los existentes
                        horariosExistentes[i].DiaId = model.Horarios[i].DiaId;
                        horariosExistentes[i].HoraId = model.Horarios[i].HoraId;
                        horariosExistentes[i].AulaId = model.Horarios[i].AulaId;
                    }
                    else
                    {
                        // Agrega los nuevos
                        db.Horario.Add(new Horario
                        {
                            CursoId = curso.Id,
                            DiaId = model.Horarios[i].DiaId,
                            HoraId = model.Horarios[i].HoraId,
                            AulaId = model.Horarios[i].AulaId
                        });
                    }
                }

                db.SaveChanges();

                // 🔹 Reemplazar las matrículas
                var matriculasAnteriores = db.Matricula.Where(m => m.CursoId == curso.Id).ToList();
                db.Matricula.RemoveRange(matriculasAnteriores);

                foreach (var horarioVM in model.Horarios)
                {
                    var horarioBD = db.Horario.FirstOrDefault(h =>
                        h.CursoId == curso.Id &&
                        h.DiaId == horarioVM.DiaId &&
                        h.HoraId == horarioVM.HoraId &&
                        h.AulaId == horarioVM.AulaId);

                    if (horarioBD != null && horarioVM.EstudiantesSeleccionados != null)
                    {
                        foreach (var estStr in horarioVM.EstudiantesSeleccionados)
                        {
                            if (int.TryParse(estStr, out int estudianteId))
                            {
                                db.Matricula.Add(new Matricula
                                {
                                    CursoId = curso.Id,
                                    EstudianteId = estudianteId,
                                    HorarioId = horarioBD.Id,
                                    FechaMatricula = DateTime.Today
                                });
                            }
                        }
                    }
                }

                try
                {
                    db.SaveChanges();
                    TempData["msg"] = "Curso actualizado correctamente.";
                }
                catch (Exception ex)
                {
                    TempData["msg"] = "Error al actualizar el curso: " + ex.Message;
                }

                return RedirectToAction("Gestion");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EliminarCursoConfirmado(int id)
        {
            using (var db = new HarmoniaDBEntities())
            {
                var curso = db.Curso.Find(id);
                if (curso == null)
                {
                    return HttpNotFound();
                }

                // Eliminar dependencias primero (Horario, Matricula, Asistencia)
                var horarios = db.Horario.Where(h => h.CursoId == id).ToList();
                foreach (var horario in horarios)
                {
                    var asistencias = db.Asistencia.Where(a => a.HorarioId == horario.Id).ToList();
                    db.Asistencia.RemoveRange(asistencias);
                }
                db.Horario.RemoveRange(horarios);

                var matriculas = db.Matricula.Where(m => m.CursoId == id).ToList();
                db.Matricula.RemoveRange(matriculas);

                db.Curso.Remove(curso);
                db.SaveChanges();
            }

            return RedirectToAction("Gestion");
        }




    }
}