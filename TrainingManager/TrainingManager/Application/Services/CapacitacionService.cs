using TrainingManager.Application.DTOs;
using TrainingManager.Application.Interfaces;
using TrainingManager.Domain.Entities;
using TrainingManager.Domain.Interfaces;

namespace TrainingManager.Application.Services
{
    public class CapacitacionService : ICapacitacionService
    {
        private readonly ICapacitacionRepository _capacitacionRepository;
        private readonly IFuncionarioRepository _funcionarioRepository;
        private readonly ITipoCapacitacionRepository _tipoCapacitacionRepository;

        public CapacitacionService(
            ICapacitacionRepository capacitacionRepository,
            IFuncionarioRepository funcionarioRepository,
            ITipoCapacitacionRepository tipoCapacitacionRepository)
        {
            _capacitacionRepository = capacitacionRepository;
            _funcionarioRepository = funcionarioRepository;
            _tipoCapacitacionRepository = tipoCapacitacionRepository;
        }

        public async Task<IEnumerable<CapacitacionDto>> GetAllCapacitacionesAsync()
        {
            var capacitaciones = await _capacitacionRepository.GetAllAsync();
            return capacitaciones.Select(MapToDto);
        }

        public async Task<CapacitacionDto?> GetCapacitacionByIdAsync(int id)
        {
            var capacitacion = await _capacitacionRepository.GetByIdWithRelationsAsync(id);
            return capacitacion != null ? MapToDto(capacitacion) : null;
        }

        public async Task<CapacitacionDto> CreateCapacitacionAsync(CreateCapacitacionDto createDto)
        {
            var capacitacion = MapToEntity(createDto);
            var createdCapacitacion = await _capacitacionRepository.CreateAsync(capacitacion);

            // Asignar funcionarios
            if (createDto.FuncionarioIds.Length > 0)
            {
                await _capacitacionRepository.AssignFuncionariosAsync(createdCapacitacion.CapacitacionID, createDto.FuncionarioIds);
                
                // Actualizar estados de funcionarios
                await UpdateFuncionariosEstadosAsync(createDto.FuncionarioIds, createDto.TipoCapacitacionID, createDto.Estado, createDto.FechaFinalizacion ?? createDto.FechaInicio);
            }

            return await GetCapacitacionByIdAsync(createdCapacitacion.CapacitacionID) ?? MapToDto(createdCapacitacion);
        }

        public async Task<CapacitacionDto> UpdateCapacitacionAsync(int id, CreateCapacitacionDto updateDto)
        {
            var capacitacion = await _capacitacionRepository.GetByIdAsync(id);
            if (capacitacion == null)
                throw new ArgumentException($"Capacitación con ID {id} no encontrada.");

            // Actualizar propiedades
            UpdateEntityFromDto(capacitacion, updateDto);
            await _capacitacionRepository.UpdateAsync(capacitacion);

            // Actualizar funcionarios asignados
            await _capacitacionRepository.RemoveFuncionariosAsync(id);
            if (updateDto.FuncionarioIds.Length > 0)
            {
                await _capacitacionRepository.AssignFuncionariosAsync(id, updateDto.FuncionarioIds);
                
                // Actualizar estados de funcionarios
                await UpdateFuncionariosEstadosAsync(updateDto.FuncionarioIds, updateDto.TipoCapacitacionID, updateDto.Estado, updateDto.FechaFinalizacion ?? updateDto.FechaInicio);
            }

            return await GetCapacitacionByIdAsync(id) ?? MapToDto(capacitacion);
        }

        public async Task DeleteCapacitacionAsync(int id)
        {
            await _capacitacionRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<CapacitacionDto>> GetCapacitacionesWithFiltersAsync(int? tipoCapacitacionId = null, int? capacitadorId = null, int? rolId = null)
        {
            var capacitaciones = await _capacitacionRepository.GetWithFiltersAsync(tipoCapacitacionId, capacitadorId, rolId);
            return capacitaciones.Select(MapToDto);
        }

        public async Task UpdateNumeroSemanaAutomaticamenteAsync()
        {
            var capacitaciones = await _capacitacionRepository.GetAllAsync();
            var elementosAActualizar = new List<Capacitacion>();

            foreach (var item in capacitaciones)
            {
                bool requiereActualizacion = false;

                // Lógica para elementos con Ensinare
                if (item.TienenEnsinareAlguno() && item.NumeroSemana != 1)
                {
                    item.NumeroSemana = 1;
                    requiereActualizacion = true;
                }
                // Lógica para elementos sin Ensinare
                else if (item.NumeroSemana != 1 && item.NumeroSemana != 0)
                {
                    item.NumeroSemana = 0;
                    requiereActualizacion = true;
                }

                if (requiereActualizacion)
                {
                    elementosAActualizar.Add(item);
                }
            }

            if (elementosAActualizar.Any())
            {
                await _capacitacionRepository.UpdateRangeAsync(elementosAActualizar);
            }
        }

        public async Task<IEnumerable<FuncionarioDto>> GetFuncionariosByCapacitacionIdAsync(int capacitacionId)
        {
            var capacitacion = await _capacitacionRepository.GetByIdWithRelationsAsync(capacitacionId);
            if (capacitacion == null)
                return Enumerable.Empty<FuncionarioDto>();

            return capacitacion.CapacitacionesFuncionarios
                .Select(cf => MapFuncionarioToDto(cf.Funcionario));
        }

        private async Task UpdateFuncionariosEstadosAsync(int[] funcionarioIds, int? tipoCapacitacionId, string? estado, DateTime? fecha)
        {
            if (tipoCapacitacionId == null || fecha == null) return;

            var tipoCapacitacion = await _tipoCapacitacionRepository.GetByIdAsync(tipoCapacitacionId.Value);
            if (tipoCapacitacion == null) return;

            var funcionariosAActualizar = new List<Funcionario>();

            foreach (var funcionarioId in funcionarioIds)
            {
                var funcionario = await _funcionarioRepository.GetByIdAsync(funcionarioId);
                if (funcionario != null)
                {
                    var fechaCapacitacion = DateOnly.FromDateTime(fecha.Value);
                    
                    switch (tipoCapacitacion.Nombre.ToLower())
                    {
                        case "sail":
                            funcionario.EstadoCapacitacionSAIL = estado ?? "Pendiente";
                            funcionario.FechaCapacitacionSAIL = fechaCapacitacion;
                            break;
                        case "ibmi2":
                            funcionario.EstadoCapacitacionI2 = estado ?? "Pendiente";
                            funcionario.FechaCapacitacionI2 = fechaCapacitacion;
                            break;
                        case "guardian":
                            funcionario.EstadoCapacitacionGuardian = estado ?? "Pendiente";
                            funcionario.FechaCapacitacionGuardian = fechaCapacitacion;
                            break;
                    }
                    funcionariosAActualizar.Add(funcionario);
                }
            }

            if (funcionariosAActualizar.Any())
            {
                await _funcionarioRepository.UpdateRangeAsync(funcionariosAActualizar);
            }
        }

        private CapacitacionDto MapToDto(Capacitacion capacitacion)
        {
            return new CapacitacionDto
            {
                CapacitacionID = capacitacion.CapacitacionID,
                SolicitudID = capacitacion.SolicitudID,
                TipoCapacitacionID = capacitacion.TipoCapacitacionID,
                CapacitadorID = capacitacion.CapacitadorID,
                RolID = capacitacion.RolID,
                ModalidadID = capacitacion.ModalidadID,
                Titulo = capacitacion.Titulo,
                FechaInicio = capacitacion.FechaInicio,
                FechaFinalizacion = capacitacion.FechaFinalizacion,
                NumeroSemana = capacitacion.NumeroSemana,
                Mes = capacitacion.Mes,
                DiasCursados = capacitacion.DiasCursados,
                EsRecapacitacion = capacitacion.EsRecapacitacion,
                Estado = capacitacion.Estado,
                CantHoras = capacitacion.CantHoras,
                Observaciones = capacitacion.Observaciones,
                TipoCapacitacionNombre = capacitacion.TipoCapacitacion?.Nombre,
                CapacitadorNombre = capacitacion.Capacitador?.Nombre,
                RolNombre = capacitacion.Rol?.Nombre,
                ModalidadNombre = capacitacion.Modalidad?.Nombre,
                Funcionarios = capacitacion.CapacitacionesFuncionarios?.Select(cf => MapFuncionarioToDto(cf.Funcionario)).ToList() ?? new List<FuncionarioDto>()
            };
        }

        private FuncionarioDto MapFuncionarioToDto(Funcionario funcionario)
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

        private Capacitacion MapToEntity(CreateCapacitacionDto dto)
        {
            return new Capacitacion
            {
                SolicitudID = dto.SolicitudID,
                TipoCapacitacionID = dto.TipoCapacitacionID,
                CapacitadorID = dto.CapacitadorID,
                RolID = dto.RolID,
                ModalidadID = dto.ModalidadID,
                Titulo = dto.Titulo,
                FechaInicio = dto.FechaInicio,
                FechaFinalizacion = dto.FechaFinalizacion,
                NumeroSemana = dto.NumeroSemana,
                Mes = dto.Mes,
                DiasCursados = dto.DiasCursados,
                EsRecapacitacion = dto.EsRecapacitacion,
                Estado = dto.Estado,
                CantHoras = dto.CantHoras,
                Observaciones = dto.Observaciones
            };
        }

        private void UpdateEntityFromDto(Capacitacion entity, CreateCapacitacionDto dto)
        {
            entity.SolicitudID = dto.SolicitudID;
            entity.TipoCapacitacionID = dto.TipoCapacitacionID;
            entity.CapacitadorID = dto.CapacitadorID;
            entity.RolID = dto.RolID;
            entity.ModalidadID = dto.ModalidadID;
            entity.Titulo = dto.Titulo;
            entity.FechaInicio = dto.FechaInicio;
            entity.FechaFinalizacion = dto.FechaFinalizacion;
            entity.NumeroSemana = dto.NumeroSemana;
            entity.Mes = dto.Mes;
            entity.DiasCursados = dto.DiasCursados;
            entity.EsRecapacitacion = dto.EsRecapacitacion;
            entity.Estado = dto.Estado;
            entity.CantHoras = dto.CantHoras;
            entity.Observaciones = dto.Observaciones;
        }
    }
}