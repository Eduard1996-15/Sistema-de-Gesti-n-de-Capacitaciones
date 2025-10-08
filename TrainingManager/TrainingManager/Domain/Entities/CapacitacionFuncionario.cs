using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TrainingManager.Domain.Entities
{
    public class CapacitacionFuncionario
    {
        [Key]
        public int CapacitacionFuncionarioID { get; set; }

        public int CapacitacionID { get; set; }
        public int FuncionarioID { get; set; }

        // Propiedades adicionales de la relación si las necesita
        [DataType(DataType.Date)]
        public DateTime? FechaAsignacion { get; set; } = DateTime.Now;

        // Navegación
        [ForeignKey("CapacitacionID")]
        public Capacitacion Capacitacion { get; set; } = null!;

        [ForeignKey("FuncionarioID")]
        public Funcionario Funcionario { get; set; } = null!;

        public bool TieneEnsinare()
        {
            return this.Funcionario.TieneEnsinare;
        }
    }
}