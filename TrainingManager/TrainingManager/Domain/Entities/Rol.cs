using System.ComponentModel.DataAnnotations;

namespace TrainingManager.Domain.Entities
{
    public class Rol
    {
        [Key]
        public int RolID { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder los 50 caracteres")]
        [Display(Name = "Nombre del rol")]
        public string Nombre { get; set; } = null!;

        [StringLength(255, ErrorMessage = "La descripción no puede exceder los 255 caracteres")]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        // Propiedad de navegación
        public ICollection<Capacitacion> Capacitaciones { get; set; } = new List<Capacitacion>();
    }
}