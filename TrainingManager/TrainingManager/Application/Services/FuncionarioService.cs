using TrainingManager.Application.DTOs;
using TrainingManager.Application.Interfaces;
using TrainingManager.Domain.Entities;
using TrainingManager.Domain.Interfaces;

namespace TrainingManager.Application.Services
{
    public class FuncionarioService : IFuncionarioService
    {
        private readonly IFuncionarioRepository _funcionarioRepository;

        public FuncionarioService(IFuncionarioRepository funcionarioRepository)
        {
            _funcionarioRepository = funcionarioRepository;
        }

        public async Task<IEnumerable<FuncionarioDto>> GetAllFuncionariosAsync()
        {
            var funcionarios = await _funcionarioRepository.GetAllAsync();
            return funcionarios.Select(MapToDto);
        }

        public async Task<FuncionarioDto?> GetFuncionarioByIdAsync(int id)
        {
            var funcionario = await _funcionarioRepository.GetByIdAsync(id);
            return funcionario != null ? MapToDto(funcionario) : null;
        }

        public async Task<FuncionarioDto?> GetFuncionarioByCedulaAsync(string cedula)
        {
            var funcionario = await _funcionarioRepository.GetByCedulaAsync(cedula);
            return funcionario != null ? MapToDto(funcionario) : null;
        }

        public async Task<FuncionarioDto> CreateFuncionarioAsync(FuncionarioDto funcionarioDto)
        {
            var funcionario = MapToEntity(funcionarioDto);
            var createdFuncionario = await _funcionarioRepository.CreateAsync(funcionario);
            return MapToDto(createdFuncionario);
        }

        public async Task<FuncionarioDto> UpdateFuncionarioAsync(int id, FuncionarioDto funcionarioDto)
        {
            var funcionario = await _funcionarioRepository.GetByIdAsync(id);
            if (funcionario == null)
                throw new ArgumentException($"Funcionario con ID {id} no encontrado.");

            UpdateEntityFromDto(funcionario, funcionarioDto);
            var updatedFuncionario = await _funcionarioRepository.UpdateAsync(funcionario);
            return MapToDto(updatedFuncionario);
        }

        public async Task DeleteFuncionarioAsync(int id)
        {
            await _funcionarioRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsFuncionarioByCedulaAsync(string cedula)
        {
            return await _funcionarioRepository.ExistsByCedulaAsync(cedula);
        }

        public async Task UpdateEstadoCapacitacionAsync(int funcionarioId, string tipoCapacitacion, string estado, DateOnly? fecha)
        {
            var funcionario = await _funcionarioRepository.GetByIdAsync(funcionarioId);
            if (funcionario == null) return;

            switch (tipoCapacitacion.ToLower())
            {
                case "sail":
                    funcionario.EstadoCapacitacionSAIL = estado;
                    if (fecha.HasValue)
                        funcionario.FechaCapacitacionSAIL = fecha.Value;
                    break;
                case "ibmi2":
                    funcionario.EstadoCapacitacionI2 = estado;
                    if (fecha.HasValue)
                        funcionario.FechaCapacitacionI2 = fecha.Value;
                    break;
                case "guardian":
                    funcionario.EstadoCapacitacionGuardian = estado;
                    if (fecha.HasValue)
                        funcionario.FechaCapacitacionGuardian = fecha.Value;
                    break;
            }

            await _funcionarioRepository.UpdateAsync(funcionario);
        }

        private FuncionarioDto MapToDto(Funcionario funcionario)
        {
            return new FuncionarioDto
            {
                FuncionarioID = funcionario.FuncionarioID,
                Cedula = funcionario.Cedula,
                Nombre = funcionario.Nombre,
                Apellido = funcionario.Apellido,
                Jerarquia = funcionario.Jerarquia,
                Dependencia = funcionario.Dependencia,
                CorreoElectronico = funcionario.CorreoElectronico,
                Telefono = funcionario.Telefono,
                FechaIngreso = funcionario.FechaIngreso,
                TieneEnsinare = funcionario.TieneEnsinare,
                Observaciones = funcionario.Observaciones,
                FechaCapacitacionSAIL = funcionario.FechaCapacitacionSAIL,
                EstadoCapacitacionSAIL = funcionario.EstadoCapacitacionSAIL,
                EstaCapacitadoSAIL = funcionario.EstaCapacitadoSAIL,
                FechaCapacitacionI2 = funcionario.FechaCapacitacionI2,
                EstadoCapacitacionI2 = funcionario.EstadoCapacitacionI2,
                EstaCapacitadoI2 = funcionario.EstaCapacitadoI2,
                FechaCapacitacionGuardian = funcionario.FechaCapacitacionGuardian,
                EstadoCapacitacionGuardian = funcionario.EstadoCapacitacionGuardian,
                EstaCapacitadoGuardian = funcionario.EstaCapacitadoGuardian
            };
        }

        private Funcionario MapToEntity(FuncionarioDto dto)
        {
            return new Funcionario
            {
                FuncionarioID = dto.FuncionarioID,
                Cedula = dto.Cedula,
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Jerarquia = dto.Jerarquia,
                Dependencia = dto.Dependencia,
                CorreoElectronico = dto.CorreoElectronico,
                Telefono = dto.Telefono,
                FechaIngreso = dto.FechaIngreso,
                TieneEnsinare = dto.TieneEnsinare,
                Observaciones = dto.Observaciones,
                FechaCapacitacionSAIL = dto.FechaCapacitacionSAIL,
                EstadoCapacitacionSAIL = dto.EstadoCapacitacionSAIL,
                EstaCapacitadoSAIL = dto.EstaCapacitadoSAIL,
                FechaCapacitacionI2 = dto.FechaCapacitacionI2,
                EstadoCapacitacionI2 = dto.EstadoCapacitacionI2,
                EstaCapacitadoI2 = dto.EstaCapacitadoI2,
                FechaCapacitacionGuardian = dto.FechaCapacitacionGuardian,
                EstadoCapacitacionGuardian = dto.EstadoCapacitacionGuardian,
                EstaCapacitadoGuardian = dto.EstaCapacitadoGuardian
            };
        }

        private void UpdateEntityFromDto(Funcionario entity, FuncionarioDto dto)
        {
            entity.Cedula = dto.Cedula;
            entity.Nombre = dto.Nombre;
            entity.Apellido = dto.Apellido;
            entity.Jerarquia = dto.Jerarquia;
            entity.Dependencia = dto.Dependencia;
            entity.CorreoElectronico = dto.CorreoElectronico;
            entity.Telefono = dto.Telefono;
            entity.FechaIngreso = dto.FechaIngreso;
            entity.TieneEnsinare = dto.TieneEnsinare;
            entity.Observaciones = dto.Observaciones;
            entity.FechaCapacitacionSAIL = dto.FechaCapacitacionSAIL;
            entity.EstadoCapacitacionSAIL = dto.EstadoCapacitacionSAIL;
            entity.EstaCapacitadoSAIL = dto.EstaCapacitadoSAIL;
            entity.FechaCapacitacionI2 = dto.FechaCapacitacionI2;
            entity.EstadoCapacitacionI2 = dto.EstadoCapacitacionI2;
            entity.EstaCapacitadoI2 = dto.EstaCapacitadoI2;
            entity.FechaCapacitacionGuardian = dto.FechaCapacitacionGuardian;
            entity.EstadoCapacitacionGuardian = dto.EstadoCapacitacionGuardian;
            entity.EstaCapacitadoGuardian = dto.EstaCapacitadoGuardian;
        }
    }
}