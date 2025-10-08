using TrainingManager.Domain.Entities;

namespace TrainingManager.Domain.Interfaces
{
    public interface ITipoCapacitacionRepository
    {
        Task<IEnumerable<TipoCapacitacion>> GetAllAsync();
        Task<TipoCapacitacion?> GetByIdAsync(int id);
        Task<TipoCapacitacion?> GetByNombreAsync(string nombre);
        Task<TipoCapacitacion> CreateAsync(TipoCapacitacion tipoCapacitacion);
        Task<TipoCapacitacion> UpdateAsync(TipoCapacitacion tipoCapacitacion);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}