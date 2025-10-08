using TrainingManager.Application.DTOs;

namespace TrainingManager.Application.Interfaces
{
    public interface ICapacitacionService
    {
        Task<IEnumerable<CapacitacionDto>> GetAllCapacitacionesAsync();
        Task<CapacitacionDto?> GetCapacitacionByIdAsync(int id);
        Task<CapacitacionDto> CreateCapacitacionAsync(CreateCapacitacionDto createDto);
        Task<CapacitacionDto> UpdateCapacitacionAsync(int id, CreateCapacitacionDto updateDto);
        Task DeleteCapacitacionAsync(int id);
        Task<IEnumerable<CapacitacionDto>> GetCapacitacionesWithFiltersAsync(int? tipoCapacitacionId = null, int? capacitadorId = null, int? rolId = null);
        Task UpdateNumeroSemanaAutomaticamenteAsync();
        Task<IEnumerable<FuncionarioDto>> GetFuncionariosByCapacitacionIdAsync(int capacitacionId);
    }
}