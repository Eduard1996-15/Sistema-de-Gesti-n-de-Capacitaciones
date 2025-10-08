using System.ComponentModel.DataAnnotations;

namespace TrainingManager.Domain.Entities
{
    public class Modalidad
    {
        [Key]
        public int ModalidadID { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = null!; // Presencial/Zoom

        // Propiedades de navegación
        public ICollection<Capacitacion> Capacitaciones { get; set; } = new List<Capacitacion>();
    }
}