using TrainingManager.Application.DTOs;

namespace TrainingManager.Application.Interfaces
{
    public interface IFuncionarioService
    {
        Task<IEnumerable<FuncionarioDto>> GetAllFuncionariosAsync();
        Task<FuncionarioDto?> GetFuncionarioByIdAsync(int id);
        Task<FuncionarioDto?> GetFuncionarioByCedulaAsync(string cedula);
        Task<FuncionarioDto> CreateFuncionarioAsync(FuncionarioDto funcionarioDto);
        Task<FuncionarioDto> UpdateFuncionarioAsync(int id, FuncionarioDto funcionarioDto);
        Task DeleteFuncionarioAsync(int id);
        Task<bool> ExistsFuncionarioByCedulaAsync(string cedula);
        Task UpdateEstadoCapacitacionAsync(int funcionarioId, string tipoCapacitacion, string estado, DateOnly? fecha);
    }
}