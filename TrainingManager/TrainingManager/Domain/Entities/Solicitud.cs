using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrainingManager.Domain.Entities
{
    public class Solicitud
    {
        [Key]
        public int SolicitudID { get; set; }

        [Required]
        public int FuncionarioID { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaSolicitud { get; set; }

        [StringLength(255)]
        public string? AsuntoCorreo { get; set; }

        [StringLength(50)]
        public string? NumeroMemo { get; set; }

        [StringLength(50)]
        public string? Estado { get; set; } // Pendiente, Aprobada, Denegada, etc.

        public string? Observaciones { get; set; }

        // Propiedades de navegación
        [ForeignKey("FuncionarioID")]
        public Funcionario Funcionario { get; set; } = null!;
        
        public ICollection<Capacitacion> Capacitaciones { get; set; } = new List<Capacitacion>();
    }
}