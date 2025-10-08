namespace TrainingManager.Application.DTOs
{
    public class CreateCapacitacionDto
    {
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
        public int[] FuncionarioIds { get; set; } = Array.Empty<int>();
    }
}