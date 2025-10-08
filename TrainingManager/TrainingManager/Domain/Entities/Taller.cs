using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrainingManager.Domain.Entities
{
    public class Taller
    {
        [Key]
        public int TallerID { get; set; }

        public int? FuncionarioID { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaCapacitacion { get; set; }

        public int? CapacitadorID { get; set; }

        [StringLength(255)]
        public string? Tema { get; set; }

        // Propiedades de navegación
        [ForeignKey("FuncionarioID")]
        public Funcionario? Funcionario { get; set; }

        [ForeignKey("CapacitadorID")]
        public Capacitador? Capacitador { get; set; }
    }
}