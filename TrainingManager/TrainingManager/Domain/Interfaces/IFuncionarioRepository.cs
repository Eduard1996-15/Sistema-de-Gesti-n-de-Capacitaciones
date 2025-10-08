using TrainingManager.Domain.Entities;

namespace TrainingManager.Domain.Interfaces
{
    public interface IFuncionarioRepository
    {
        Task<IEnumerable<Funcionario>> GetAllAsync();
        Task<Funcionario?> GetByIdAsync(int id);
        Task<Funcionario?> GetByCedulaAsync(string cedula);
        Task<Funcionario> CreateAsync(Funcionario funcionario);
        Task<Funcionario> UpdateAsync(Funcionario funcionario);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsByCedulaAsync(string cedula);
        Task UpdateRangeAsync(IEnumerable<Funcionario> funcionarios);
        Task<IEnumerable<Funcionario>> GetWithCapacitacionesAsync();
    }
}