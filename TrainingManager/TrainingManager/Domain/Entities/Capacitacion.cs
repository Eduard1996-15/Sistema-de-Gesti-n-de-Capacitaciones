using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrainingManager.Domain.Entities
{
    public class Capacitacion
    {
        [Key]
        public int CapacitacionID { get; set; }

        public int? SolicitudID { get; set; }
        public int? FuncionarioID { get; set; }
        public int? TipoCapacitacionID { get; set; }
        public int? CapacitadorID { get; set; }
        public int? RolID { get; set; }
        public int? ModalidadID { get; set; }
        public string Titulo { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaInicio { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaFinalizacion { get; set; }

        public int? NumeroSemana { get; set; }

        [StringLength(20)]
        public string? Mes { get; set; }

        public int? DiasCursados { get; set; }

        public bool EsRecapacitacion { get; set; } = false;

        [StringLength(50)]
        public string? Estado { get; set; }

        public decimal? CantHoras { get; set; }

        public string? Observaciones { get; set; }

        // Propiedades de navegación
        [ForeignKey("SolicitudID")]
        public Solicitud? Solicitud { get; set; }

        public ICollection<CapacitacionFuncionario> CapacitacionesFuncionarios { get; set; } = new List<CapacitacionFuncionario>();

        [ForeignKey("TipoCapacitacionID")]
        public TipoCapacitacion? TipoCapacitacion { get; set; }

        [ForeignKey("CapacitadorID")]
        public Capacitador? Capacitador { get; set; }

        [ForeignKey("RolID")]
        public Rol? Rol { get; set; }

        [ForeignKey("ModalidadID")]
        public Modalidad? Modalidad { get; set; }

        public bool TienenEnsinareAlguno()
        {
            foreach (var item in CapacitacionesFuncionarios)
            {
                return item.TieneEnsinare() == true;
            }
            return false;
        }
    }
}