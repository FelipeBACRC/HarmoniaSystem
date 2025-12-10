using System;
using System.Collections.Generic;

namespace Harmonia.Models
{
    public class HorarioModel
    {
        public int Id { get; set; }
        public int DiaId { get; set; }
        public string DiaNombre { get; set; } 
        public int? HoraId { get; set; }
        public string HoraDescripcion { get; set; } 
        public int AulaId { get; set; }
        public int CursoId { get; set; }
        public string AulaNombre { get; set; }
        public CursoModel Curso { get; set; }
        public List<int> EstudiantesSeleccionados { get; set; } = new List<int>();

    }
}

