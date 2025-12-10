using System.ComponentModel.DataAnnotations;

namespace Harmonia.Models
{
    public class CambioContrasenaModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ingrese la contraseña actual")]
        public string ContrasenaActual { get; set; }

        [Required(ErrorMessage = "Ingrese la nueva contraseña")]
        [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
        public string NuevaContrasena { get; set; }

        [Required(ErrorMessage = "Confirme la nueva contraseña")]
        [Compare("NuevaContrasena", ErrorMessage = "Las contraseñas no coinciden")]
        public string ConfirmarContrasena { get; set; }
    }

}