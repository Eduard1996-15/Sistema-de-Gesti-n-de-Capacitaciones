using TrainingManager.Domain.Entities;

namespace TrainingManager.Domain.Interfaces
{
    public interface IModalidadRepository
    {
        Task<IEnumerable<Modalidad>> GetAllAsync();
        Task<Modalidad?> GetByIdAsync(int id);
        Task<Modalidad?> GetByNombreAsync(string nombre);
        Task<Modalidad> CreateAsync(Modalidad modalidad);
        Task<Modalidad> UpdateAsync(Modalidad modalidad);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}