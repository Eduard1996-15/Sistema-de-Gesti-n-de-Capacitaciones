using System.ComponentModel.DataAnnotations;

namespace TrainingManager.Domain.Entities
{
    public class Capacitador
    {
        [Key]
        public int CapacitadorID { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = null!;

        public bool Activo { get; set; } = true;

        // Propiedades de navegación
        public ICollection<Capacitacion> Capacitaciones { get; set; } = new List<Capacitacion>();
        public ICollection<Taller> Talleres { get; set; } = new List<Taller>();
    }
}