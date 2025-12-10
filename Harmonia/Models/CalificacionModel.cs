using System.Collections.Generic;
namespace Harmonia.Models
{
    public class CalificacionViewModel
    {
        public CursoModel Curso { get; set; }
        public List<CalificacionModel> Calificaciones { get; set; }
    }

    public class CalificacionModel
    {
        public int Id { get; set; }
        public int EstudianteId { get; set; }
        public string NombreEstudiante { get; set; }
        public int CursoId { get; set; }
        public int Nota { get; set; }
        public string Retroalimentacion { get; set; }
        public bool Estado { get; set; }
    }
}
