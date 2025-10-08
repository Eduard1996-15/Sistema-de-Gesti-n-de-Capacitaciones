using TrainingManager.Domain.Entities;

namespace TrainingManager.Domain.Interfaces
{
    public interface ICapacitacionRepository
    {
        Task<IEnumerable<Capacitacion>> GetAllAsync();
        Task<Capacitacion?> GetByIdAsync(int id);
        Task<Capacitacion?> GetByIdWithRelationsAsync(int id);
        Task<IEnumerable<Capacitacion>> GetWithFiltersAsync(int? tipoCapacitacionId = null, int? capacitadorId = null, int? rolId = null);
        Task<Capacitacion> CreateAsync(Capacitacion capacitacion);
        Task<Capacitacion> UpdateAsync(Capacitacion capacitacion);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task AssignFuncionariosAsync(int capacitacionId, int[] funcionarioIds);
        Task RemoveFuncionariosAsync(int capacitacionId);
        Task<IEnumerable<Capacitacion>> GetByTipoCapacitacionAsync(string tipoCapacitacion);
        Task UpdateRangeAsync(IEnumerable<Capacitacion> capacitaciones);
    }
}