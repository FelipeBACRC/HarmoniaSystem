using System;
using System.ComponentModel.DataAnnotations;

namespace Harmonia.Models
{
    public class EvaluacionDocenteListadoVM
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public bool Publicado { get; set; }
        public bool EstaVigente { get; set; }
        public bool MostrarComoIframe { get; set; }
        public string UrlFormulario { get; set; }
    }

    public class EvaluacionDocenteFormularioVM
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        [Display(Name = "Titulo")]
        public string Titulo { get; set; }

        [StringLength(500)]
        [Display(Name = "Descripcion")]
        public string Descripcion { get; set; }

        [Required]
        [StringLength(500)]
        [Display(Name = "URL de Google Forms")]
        public string UrlFormulario { get; set; }

        [Required]
        [Display(Name = "Fecha de inicio")]
        public DateTime FechaInicio { get; set; }

        [Required]
        [Display(Name = "Fecha de finalizacion")]
        public DateTime FechaFin { get; set; }

        [Display(Name = "Publicar inmediatamente?")]
        public bool Publicado { get; set; }

        [Display(Name = "Mostrar embebido en la pagina")]
        public bool MostrarComoIframe { get; set; }
    }

    public class EvaluacionDocenteEstudianteVM
    {
        public bool HayFormularioActivo { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string UrlFormulario { get; set; }
        public string UrlEmbed { get; set; }
        public bool MostrarComoIframe { get; set; }
        public DateTime FechaFin { get; set; }
    }

    public class EvaluacionDocenteDetalleVM
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string UrlFormulario { get; set; }
        public string UrlEmbed { get; set; }
        public bool MostrarComoIframe { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public bool Publicado { get; set; }
    }
}
