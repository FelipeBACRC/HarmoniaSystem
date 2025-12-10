using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Harmonia.Models
{
    public class DashboardModel
    {
        public int IdRol { get; set; }

        public DashboardAdminVM Admin { get; set; }
        public DashboardProfesorVM Profesor { get; set; }
        public DashboardEstudianteVM Estudiante { get; set; }
    }

    public class DashboardAdminVM
    {
        public int TotalEstudiantes { get; set; }
        public int TotalProfesores { get; set; }
        public int CursosActivos { get; set; }
        public decimal PromedioGeneral { get; set; }
        public List<string> LabelsNiveles { get; set; }
        public List<int> DataNiveles { get; set; }
        public List<string> CursosLabels { get; set; }
        public List<decimal> CursosPromedios { get; set; }
        public List<string> AsistenciasLabels { get; set; }
        public List<int> AsistenciasData { get; set; }
    }


    public class DashboardProfesorVM
    {
        public string NombreProfesor { get; set; }
        public int TotalEstudiantes { get; set; }
        public int TotalCursos { get; set; }
        public decimal PromedioGeneral { get; set; }
        public List<string> CursosLabels { get; set; }
        public List<decimal> CursosPromedios { get; set; }
        public List<string> AsistenciaLabels { get; set; }
        public List<int> AsistenciaData { get; set; }
        public List<string> GruposLabels { get; set; }
        public List<int> GruposRendimiento { get; set; }
    }



    public class DashboardEstudianteVM
    {
        public string NombreEstudiante { get; set; }
        public decimal PromedioGeneral { get; set; }
        public int PorcentajeAsistencia { get; set; }
        public List<string> LabelsEvolucionNotas { get; set; }
        public List<decimal> DataEvolucionNotas { get; set; }
        public List<string> MateriasLabels { get; set; }
        public List<decimal> MateriasPromedios { get; set; }
        public int CantAprobadas { get; set; }
        public int CantReprobadas { get; set; }
    }


}
