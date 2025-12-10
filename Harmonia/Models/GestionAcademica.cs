using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Harmonia.Models
{
    public class GestionAcademica
    {
        public List<MateriaModel> Materias { get; set; } = new List<MateriaModel>();
        public List<CursoModel> Cursos { get; set; } = new List<CursoModel>();
    }
}