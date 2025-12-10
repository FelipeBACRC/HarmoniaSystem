namespace Harmonia.Models
{
    public class MateriaModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Tipo { get; set; } // Ejemplo: Teórica, Práctica
        public bool Activa { get; set; }
    }
}