using System.ComponentModel.DataAnnotations;

namespace TrainingManager.Domain.Entities
{
    public class TipoCapacitacion
    {
        [Key]
        public int TipoCapacitacionID { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = null!;

        [StringLength(255)]
        public string? Descripcion { get; set; }

        // Propiedades de navegación
        public ICollection<Capacitacion> Capacitaciones { get; set; } = new List<Capacitacion>();
        public ICollection<EstadisticaAnual> EstadisticasAnuales { get; set; } = new List<EstadisticaAnual>();
    }
}