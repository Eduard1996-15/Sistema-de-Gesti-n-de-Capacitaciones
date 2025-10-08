using TrainingManager.Domain.Entities;

namespace TrainingManager.Domain.Interfaces
{
    public interface ISolicitudRepository
    {
        Task<IEnumerable<Solicitud>> GetAllAsync();
        Task<Solicitud?> GetByIdAsync(int id);
        Task<Solicitud?> GetByIdWithRelationsAsync(int id);
        Task<Solicitud> CreateAsync(Solicitud solicitud);
        Task<Solicitud> UpdateAsync(Solicitud solicitud);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<Solicitud>> GetByFuncionarioIdAsync(int funcionarioId);
    }
}