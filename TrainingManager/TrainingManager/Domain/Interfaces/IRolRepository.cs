using TrainingManager.Domain.Entities;

namespace TrainingManager.Domain.Interfaces
{
    public interface IRolRepository
    {
        Task<IEnumerable<Rol>> GetAllAsync();
        Task<Rol?> GetByIdAsync(int id);
        Task<Rol?> GetByNombreAsync(string nombre);
        Task<Rol> CreateAsync(Rol rol);
        Task<Rol> UpdateAsync(Rol rol);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}