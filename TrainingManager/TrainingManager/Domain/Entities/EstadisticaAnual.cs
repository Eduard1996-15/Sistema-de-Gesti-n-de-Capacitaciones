using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrainingManager.Domain.Entities
{
    public class EstadisticaAnual
    {
        [Key]
        public int EstadisticaID { get; set; }

        [Required]
        public int Anio { get; set; }

        public int? TipoCapacitacionID { get; set; }

        public int CantidadCapacitaciones { get; set; }

        // Propiedades de navegación
        [ForeignKey("TipoCapacitacionID")]
        public TipoCapacitacion? TipoCapacitacion { get; set; }
    }
}