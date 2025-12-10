namespace Harmonia.Models
{
    public class UsuarioModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string NombreCompleto => $"{Nombre} {Apellido}";
        public string Email { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public string Contrasena { get; set; }
        public int RolId { get; set; }
        public bool EstadoUsuario { get; set; }
        public RolModel Rol { get; set; }
        public string GetFullName()
        {
            return $"{Nombre} {Apellido}";
        }
        public bool EsEstudiante => Rol?.Nombre == "Estudiante";
        public bool EsProfesor => Rol?.Nombre == "Profesor";

        public bool EsAdministrador => Rol?.Nombre == "Administrador";
        public int? EstadoAsistenciaId { get; set; }
        public EstadoAsistenciaModel EstadoAsistencia { get; set; }
    }
}