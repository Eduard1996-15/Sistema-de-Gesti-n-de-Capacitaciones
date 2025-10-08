using Microsoft.EntityFrameworkCore;
using TrainingManager.Data;
using TrainingManager.Domain.Entities;
using TrainingManager.Domain.Interfaces;

namespace TrainingManager.Infrastructure.Repositories
{
    public class CapacitacionRepository : ICapacitacionRepository
    {
        private readonly ApplicationDbContext _context;

        public CapacitacionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Capacitacion>> GetAllAsync()
        {
            return await _context.Capacitaciones
                .Include(c => c.Capacitador)
                .Include(c => c.CapacitacionesFuncionarios)
                    .ThenInclude(cf => cf.Funcionario)
                .Include(c => c.Modalidad)
                .Include(c => c.Rol)
                .Include(c => c.Solicitud)
                .Include(c => c.TipoCapacitacion)
                .ToListAsync();
        }

        public async Task<Capacitacion?> GetByIdAsync(int id)
        {
            return await _context.Capacitaciones.FindAsync(id);
        }

        public async Task<Capacitacion?> GetByIdWithRelationsAsync(int id)
        {
            return await _context.Capacitaciones
                .Include(c => c.Capacitador)
                .Include(c => c.CapacitacionesFuncionarios)
                    .ThenInclude(cf => cf.Funcionario)
                .Include(c => c.Modalidad)
                .Include(c => c.Rol)
                .Include(c => c.Solicitud)
                .Include(c => c.TipoCapacitacion)
                .FirstOrDefaultAsync(c => c.CapacitacionID == id);
        }

        public async Task<IEnumerable<Capacitacion>> GetWithFiltersAsync(int? tipoCapacitacionId = null, int? capacitadorId = null, int? rolId = null)
        {
            var query = _context.Capacitaciones
                .Include(c => c.Capacitador)
                .Include(c => c.CapacitacionesFuncionarios)
                    .ThenInclude(cf => cf.Funcionario)
                .Include(c => c.Modalidad)
                .Include(c => c.Rol)
                .Include(c => c.Solicitud)
                .Include(c => c.TipoCapacitacion)
                .AsQueryable();

            if (tipoCapacitacionId.HasValue)
                query = query.Where(c => c.TipoCapacitacionID == tipoCapacitacionId);

            if (capacitadorId.HasValue)
                query = query.Where(c => c.CapacitadorID == capacitadorId);

            if (rolId.HasValue)
                query = query.Where(c => c.RolID == rolId);

            return await query.ToListAsync();
        }

        public async Task<Capacitacion> CreateAsync(Capacitacion capacitacion)
        {
            if (capacitacion.FechaInicio.HasValue)
                capacitacion.FechaInicio = DateTime.SpecifyKind(capacitacion.FechaInicio.Value.Date, DateTimeKind.Utc);
            
            if (capacitacion.FechaFinalizacion.HasValue)
                capacitacion.FechaFinalizacion = DateTime.SpecifyKind(capacitacion.FechaFinalizacion.Value.Date, DateTimeKind.Utc);

            if (!string.IsNullOrWhiteSpace(capacitacion.Observaciones))
                capacitacion.Observaciones = capacitacion.Observaciones.Trim();

            _context.Capacitaciones.Add(capacitacion);
            await _context.SaveChangesAsync();
            return capacitacion;
        }

        public async Task<Capacitacion> UpdateAsync(Capacitacion capacitacion)
        {
            if (capacitacion.FechaInicio.HasValue)
                capacitacion.FechaInicio = DateTime.SpecifyKind(capacitacion.FechaInicio.Value.Date, DateTimeKind.Utc);
            
            if (capacitacion.FechaFinalizacion.HasValue)
                capacitacion.FechaFinalizacion = DateTime.SpecifyKind(capacitacion.FechaFinalizacion.Value.Date, DateTimeKind.Utc);

            if (!string.IsNullOrWhiteSpace(capacitacion.Observaciones))
                capacitacion.Observaciones = capacitacion.Observaciones.Trim();

            _context.Entry(capacitacion).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return capacitacion;
        }

        public async Task DeleteAsync(int id)
        {
            // Primero eliminar las relaciones de la tabla intermedia
            var relacionesAEliminar = await _context.CapacitacionesFuncionarios
                .Where(cf => cf.CapacitacionID == id)
                .ToListAsync();

            if (relacionesAEliminar.Any())
            {
                _context.CapacitacionesFuncionarios.RemoveRange(relacionesAEliminar);
            }

            // Luego eliminar la capacitación
            var capacitacion = await _context.Capacitaciones.FindAsync(id);
            if (capacitacion != null)
            {
                _context.Capacitaciones.Remove(capacitacion);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Capacitaciones.AnyAsync(e => e.CapacitacionID == id);
        }

        public async Task AssignFuncionariosAsync(int capacitacionId, int[] funcionarioIds)
        {
            if (funcionarioIds != null && funcionarioIds.Length > 0)
            {
                foreach (var funcionarioId in funcionarioIds)
                {
                    var capacitacionFuncionario = new CapacitacionFuncionario
                    {
                        CapacitacionID = capacitacionId,
                        FuncionarioID = funcionarioId,
                        FechaAsignacion = DateTime.UtcNow
                    };
                    _context.CapacitacionesFuncionarios.Add(capacitacionFuncionario);
                }
                await _context.SaveChangesAsync();
            }
        }

        public async Task RemoveFuncionariosAsync(int capacitacionId)
        {
            var relacionesExistentes = await _context.CapacitacionesFuncionarios
                .Where(cf => cf.CapacitacionID == capacitacionId)
                .ToListAsync();

            _context.CapacitacionesFuncionarios.RemoveRange(relacionesExistentes);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Capacitacion>> GetByTipoCapacitacionAsync(string tipoCapacitacion)
        {
            return await _context.Capacitaciones
                .Include(c => c.TipoCapacitacion)
                .Where(c => c.TipoCapacitacion!.Nombre.ToLower() == tipoCapacitacion.ToLower())
                .ToListAsync();
        }

        public async Task UpdateRangeAsync(IEnumerable<Capacitacion> capacitaciones)
        {
            _context.UpdateRange(capacitaciones);
            await _context.SaveChangesAsync();
        }
    }
}