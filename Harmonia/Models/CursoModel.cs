using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;
using System.Web.Mvc;

namespace Harmonia.Models
{
    public class CursoModel
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Nombre del Curso")]
        public string Nombre { get; set; }

        [Required]
        [Display(Name = "Profesor")]
        public int ProfesorId { get; set; }

        [Display(Name = "Requiere Instrumento")]
        public bool RequiereInstrumento { get; set; }

        [Display(Name = "Curso Activo")]
        public bool Activo { get; set; }


        public UsuarioModel Profesor { get; set; }
        public HorarioModel Horario { get; set; }

        [Display(Name = "Estudiantes Asignados")]
        public int[] SelectedEstudianteIds { get; set; } = new int[0];

        public int TotalEstudiantes { get; set; }

        public HttpPostedFileBase ImagenCurso { get; set; }
        public string ImagenRuta { get; set; }

        public IEnumerable<SelectListItem> Profesores { get; set; }
        public IEnumerable<SelectListItem> Aulas { get; set; }
        public IEnumerable<SelectListItem> Estudiantes { get; set; }
        public IEnumerable<SelectListItem> Dias { get; set; }
        public List<HorarioInputVM> Horarios { get; set; } = new List<HorarioInputVM>();
        public List<SelectListItem> Horas { get; set; } = new List<SelectListItem>();
    }

    public class HorarioInputVM
        {
            public int Id { get; set; }

            [Required]
            [Display(Name = "Día de la Semana")]
            public int DiaId { get; set; }

            [Required]
            [Display(Name = "Horario")]
            public int? HoraId { get; set; }

            [Required]
            [Display(Name = "Aula")]
            public int AulaId { get; set; }

            public string DiaNombre { get; set; }
            public string HoraDescripcion { get; set; }
            public string AulaNombre { get; set; }

            public int CursoId { get; set; }

            public AulaModel Aula { get; set; }

            public List<string> EstudiantesSeleccionados { get; set; } = new List<string>();
        }
    public class CursoEstudianteVM
    {
        public int CursoId { get; set; }
        public string NombreCurso { get; set; }
        public string Profesor { get; set; }
        public DateTime FechaMatricula { get; set; }
        public string Dia { get; set; }
        public string HorarioDescripcion { get; set; }
        public string EstadoAsistencia { get; set; }
        public List<AsistenciaDetalleVM> DetalleAsistencia { get; set; }
        public TrabajoClaseVM TrabajoClase { get; set; }
        public EntregaEstudianteVM EntregaEstudiante { get; set; }
    }

    public class AsistenciaDetalleVM
    {
        public int NumeroClase { get; set; }
        public string Estado { get; set; }
    }
    public class TrabajoClaseVM
    {
        public int Id { get; set; }
        public int CursoId { get; set; }
        public int NumeroClase { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string ArchivoRuta { get; set; }
        [Required]
        public DateTime FechaEntrega { get; set; }
    }
    }

    public class EntregaEstudianteVM
    {
        public int Id { get; set; }
        public string ArchivoRuta { get; set; }
        public DateTime? FechaEntrega { get; set; }
    }




