using TrainingManager.Domain.Entities;

namespace TrainingManager.Domain.Interfaces
{
    public interface ICapacitadorRepository
    {
        Task<IEnumerable<Capacitador>> GetAllAsync();
        Task<IEnumerable<Capacitador>> GetAllActiveAsync();
        Task<Capacitador?> GetByIdAsync(int id);
        Task<Capacitador?> GetByNombreAsync(string nombre);
        Task<Capacitador> CreateAsync(Capacitador capacitador);
        Task<Capacitador> UpdateAsync(Capacitador capacitador);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}