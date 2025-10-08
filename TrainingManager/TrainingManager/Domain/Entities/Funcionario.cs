using System.ComponentModel.DataAnnotations;

namespace TrainingManager.Domain.Entities
{
    public class Funcionario
    {
        public Funcionario()
        {
            CapacitacionesFuncionarios = new HashSet<CapacitacionFuncionario>();
        }

        [Key]
        public int FuncionarioID { get; set; }

        [Required]
        [StringLength(20)]
        public string Cedula { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string Apellido { get; set; } = null!;

        [StringLength(50)]
        public string? Jerarquia { get; set; }

        [StringLength(50)]
        public string? Dependencia { get; set; }

        [StringLength(100)]
        [EmailAddress]
        public string? CorreoElectronico { get; set; }

        [StringLength(20)]
        [Phone]
        public string? Telefono { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaIngreso { get; set; }

        // Nuevos campos por funcionario
        public bool TieneEnsinare { get; set; } = false;

        public DateOnly? FechacreacionSAIL { get; set; }
        public DateOnly? FechacreacionI2 { get; set; }
        public DateOnly? FechacreacionGuardian { get; set; }

        public string? Observaciones { get; set; }

        // SAIL
        public DateOnly? FechaCapacitacionSAIL { get; set; }
        public string EstadoCapacitacionSAIL { get; set; } = "Pendiente";
        public bool EstaCapacitadoSAIL { get; set; } = false;

        // I2
        public DateOnly? FechaCapacitacionI2 { get; set; }
        public string EstadoCapacitacionI2 { get; set; } = "Pendiente";
        public bool EstaCapacitadoI2 { get; set; } = false;

        // Guardian
        public DateOnly? FechaCapacitacionGuardian { get; set; }
        public string EstadoCapacitacionGuardian { get; set; } = "Pendiente";
        public bool EstaCapacitadoGuardian { get; set; } = false;

        // Propiedades de navegación
        public ICollection<Solicitud> Solicitudes { get; set; } = new List<Solicitud>();
        public ICollection<CapacitacionFuncionario> CapacitacionesFuncionarios { get; set; } = new List<CapacitacionFuncionario>();
        public ICollection<Taller> Talleres { get; set; } = new List<Taller>();
    }
}