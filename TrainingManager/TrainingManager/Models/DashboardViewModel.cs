using System.Collections.Generic;

namespace TrainingManager.Models
{
    public class DashboardViewModel
    {
        // Propiedades existentes
        public int TotalFuncionarios { get; set; }
        public int TotalCapacitadores { get; set; }
        public int TotalCapacitaciones { get; set; }
        public Dictionary<int, int> CapacitacionesPorMes { get; set; } = new Dictionary<int, int>();
        public List<TipoCapacitacionStats> TiposCapacitacion { get; set; } = new List<TipoCapacitacionStats>();

        // Nuevas propiedades para capacitaciones anuales
        public int SelectedYear { get; set; } = DateTime.Now.Year;
        public DateTime StartDate { get; set; } = new DateTime(DateTime.Now.Year, 1, 1);
        public DateTime EndDate { get; set; } = new DateTime(DateTime.Now.Year, 12, 31);
        public int TotalHorasCapacitacion { get; set; }

        // Lista de tipos de capacitación para el reporte anual (SAIL, GUARDIAN WEB, etc.)
        public List<string> TiposCapacitacionAnual { get; set; } = new List<string>();

        // Datos mensuales de capacitaciones
        public List<DatosMensualesCapacitacion> DatosCapacitacionAnual { get; set; } = new List<DatosMensualesCapacitacion>();

        // Totales por tipo de capacitación
        public Dictionary<string, int> TotalesCapacitacionAnualPorTipo { get; set; } = new Dictionary<string, int>();

        // Total general de capacitaciones anuales
        public int TotalCapacitacionesAnual { get; set; }
        public int TotalCapacitacionesRegulares { get; set; }
        public int TotalRecapacitaciones { get; set; }

    }

    public class TipoCapacitacionStats
    {
        public string Nombre { get; set; }
        public int Total { get; set; }
    }

    public class DatosMensualesCapacitacion
    {
        public int Mes { get; set; }
        public string NombreMes { get; set; }
        public Dictionary<string, int> CapacitacionesPorTipo { get; set; } = new Dictionary<string, int>();
        public int Total { get; set; }
    }

}