namespace TrainingManager.Application.DTOs
{
    public class CapacitacionDto
    {
        public int CapacitacionID { get; set; }
        public int? SolicitudID { get; set; }
        public int? TipoCapacitacionID { get; set; }
        public int? CapacitadorID { get; set; }
        public int? RolID { get; set; }
        public int? ModalidadID { get; set; }
        public string Titulo { get; set; } = null!;
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFinalizacion { get; set; }
        public int? NumeroSemana { get; set; }
        public string? Mes { get; set; }
        public int? DiasCursados { get; set; }
        public bool EsRecapacitacion { get; set; }
        public string? Estado { get; set; }
        public decimal? CantHoras { get; set; }
        public string? Observaciones { get; set; }

        // Información relacionada
        public string? TipoCapacitacionNombre { get; set; }
        public string? CapacitadorNombre { get; set; }
        public string? RolNombre { get; set; }
        public string? ModalidadNombre { get; set; }
        public List<FuncionarioDto> Funcionarios { get; set; } = new();
    }
}