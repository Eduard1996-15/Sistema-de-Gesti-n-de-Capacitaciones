using Microsoft.EntityFrameworkCore;
using TrainingManager.Data;
using TrainingManager.Domain.Entities;
using TrainingManager.Domain.Interfaces;

namespace TrainingManager.Infrastructure.Repositories
{
    public class TipoCapacitacionRepository : ITipoCapacitacionRepository
    {
        private readonly ApplicationDbContext _context;

        public TipoCapacitacionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TipoCapacitacion>> GetAllAsync()
        {
            return await _context.TiposCapacitacion
                .Include(t => t.Capacitaciones)
                .Include(t => t.EstadisticasAnuales)
                .ToListAsync();
        }

        public async Task<TipoCapacitacion?> GetByIdAsync(int id)
        {
            return await _context.TiposCapacitacion.FindAsync(id);
        }

        public async Task<TipoCapacitacion?> GetByNombreAsync(string nombre)
        {
            return await _context.TiposCapacitacion
                .FirstOrDefaultAsync(t => t.Nombre.ToLower() == nombre.ToLower());
        }

        public async Task<TipoCapacitacion> CreateAsync(TipoCapacitacion tipoCapacitacion)
        {
            _context.TiposCapacitacion.Add(tipoCapacitacion);
            await _context.SaveChangesAsync();
            return tipoCapacitacion;
        }

        public async Task<TipoCapacitacion> UpdateAsync(TipoCapacitacion tipoCapacitacion)
        {
            _context.Entry(tipoCapacitacion).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return tipoCapacitacion;
        }

        public async Task DeleteAsync(int id)
        {
            var tipoCapacitacion = await _context.TiposCapacitacion.FindAsync(id);
            if (tipoCapacitacion != null)
            {
                _context.TiposCapacitacion.Remove(tipoCapacitacion);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.TiposCapacitacion.AnyAsync(e => e.TipoCapacitacionID == id);
        }
    }
}