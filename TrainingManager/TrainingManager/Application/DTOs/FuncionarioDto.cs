namespace TrainingManager.Application.DTOs
{
    public class FuncionarioDto
    {
        public int FuncionarioID { get; set; }
        public string Cedula { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public string? NombreCompleto => $"{Nombre} {Apellido}";
        public string? Jerarquia { get; set; }
        public string? Dependencia { get; set; }
        public string? CorreoElectronico { get; set; }
        public string? Telefono { get; set; }
        public DateTime? FechaIngreso { get; set; }
        public bool TieneEnsinare { get; set; }
        public string? Observaciones { get; set; }

        // Estados de capacitación
        public DateOnly? FechaCapacitacionSAIL { get; set; }
        public string EstadoCapacitacionSAIL { get; set; } = "Pendiente";
        public bool EstaCapacitadoSAIL { get; set; }

        public DateOnly? FechaCapacitacionI2 { get; set; }
        public string EstadoCapacitacionI2 { get; set; } = "Pendiente";
        public bool EstaCapacitadoI2 { get; set; }

        public DateOnly? FechaCapacitacionGuardian { get; set; }
        public string EstadoCapacitacionGuardian { get; set; } = "Pendiente";
        public bool EstaCapacitadoGuardian { get; set; }
    }
}