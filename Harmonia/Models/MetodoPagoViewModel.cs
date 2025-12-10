using System.ComponentModel.DataAnnotations;
using System.Web;

namespace Harmonia.Models
{
    public class MetodoPagoModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool Activo { get; set; }
        public string Imagen { get; set;}
        public HttpPostedFileBase ImagenFile { get; set; }

    }

}
