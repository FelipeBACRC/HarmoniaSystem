using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Harmonia.Models
{
    public class SolicitudExcepcionCreateVM
    {
        [Required] public int CursoId { get; set; }
        public int? HorarioId { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime FechaClase { get; set; }

        [Required, Display(Name = "Motivo")]
        public int TipoExcepcionId { get; set; }

        [Display(Name = "Detalle adicional"), StringLength(500)]
        public string MotivoTexto { get; set; }

        // Dropdowns
        public IEnumerable<SelectListItem> Tipos { get; set; }
        public IEnumerable<SelectListItem> Horarios { get; set; }

        public string CursoNombre { get; set; }
    }

    public class SolicitudExcepcionListItemVM
    {
        public int Id { get; set; }
        public string Estudiante { get; set; }
        public string Curso { get; set; }
        public DateTime FechaClase { get; set; }
        public string Tipo { get; set; }
        public string Estado { get; set; }
    }
}
