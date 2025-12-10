using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace Harmonia.Models
{
    public class CursoListadoModel
    {
        public int CursoId { get; set; }
        public string NombreCurso { get; set; }
        public string Profesor { get; set; }
        public bool RequiereInstrumento { get; set; }
        public string ImagenRuta { get; set; }
        public bool YaMatriculado { get; set; }

    }

    public class MatriculaResumenModel
    {
        public int CursoId { get; set; }
        public string NombreCurso { get; set; }
        public string Profesor { get; set; }
        public DateTime FechaMatricula { get; set; }
        public string Aula { get; set; }
        public string HoraCurso { get; set; }
        public string DiaCurso { get; set; }
    }


    public class ClaseAgendaModel
    {
        public int HorarioId { get; set; }
        public int CursoId { get; set; }
        public string NombreCurso { get; set; }
        public string Dia { get; set; }           
        public string Hora { get; set; }          
        public string Aula { get; set; }
        public int? SolicitudReposicionId { get; set; }
        public string EstadoReposicion { get; set; }
        public bool ReposicionEnviada
        {
            get { return SolicitudReposicionId.HasValue; }
        }
    }

    public class ClaseAsistenciaModel
    {
        public int HorarioId { get; set; }
        public int NumeroClase { get; set; }
        public string Dia { get; set; }         
        public string Hora { get; set; }        
        public string Estado { get; set; }       
    }

    public class CursoHistorialModel
    {
        public int CursoId { get; set; }
        public string NombreCurso { get; set; }
        public string Profesor { get; set; }
        public int TotalClases { get; set; }
        public int Presentes { get; set; }
        public int Ausentes { get; set; }
        public double PorcentajeAsistencia { get; set; }
        public List<ClaseAsistenciaModel> Detalle { get; set; } = new List<ClaseAsistenciaModel>();
    }

    public class HistorialAcademicoModel
    {
        public List<CursoHistorialModel> Cursos { get; set; } = new List<CursoHistorialModel>();
    }

    public class CursoViewEstudianteModel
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
            [Required]
            [Display(Name = "Estudiante")]
            public int EstudianteId { get; set; }

            [Display(Name = "Requiere Instrumento")]
            public bool RequiereInstrumento { get; set; }

            public UsuarioModel Profesor { get; set; }
            public HorarioModel Horario { get; set; }

            [Display(Name = "Estudiantes Asignados")]
            public int[] SelectedEstudianteIds { get; set; } = new int[0];

            public int TotalEstudiantes { get; set; }

            public HttpPostedFileBase ImagenCurso { get; set; }
            public string ImagenRuta { get; set; }

        }
    }
}

