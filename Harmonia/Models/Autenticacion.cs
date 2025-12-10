using Harmonia.EF;

namespace Harmonia.Models
{
    public class Autenticacion
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Correo { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Contrasenna { get; set; }
        public int RolId { get; set; }
        public bool EstadoUsuario { get; set; }
        public virtual Rol Rol { get; set; }


    }
}