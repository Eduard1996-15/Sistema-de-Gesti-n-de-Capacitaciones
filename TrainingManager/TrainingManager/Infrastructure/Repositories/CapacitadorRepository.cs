using Microsoft.EntityFrameworkCore;
using TrainingManager.Data;
using TrainingManager.Domain.Entities;
using TrainingManager.Domain.Interfaces;

namespace TrainingManager.Infrastructure.Repositories
{
    public class CapacitadorRepository : ICapacitadorRepository
    {
        private readonly ApplicationDbContext _context;

        public CapacitadorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Capacitador>> GetAllAsync()
        {
            return await _context.Capacitadores
                .Include(c => c.Capacitaciones)
                .Include(c => c.Talleres)
                .ToListAsync();
        }

        public async Task<IEnumerable<Capacitador>> GetAllActiveAsync()
        {
            return await _context.Capacitadores
                .Where(c => c.Activo)
                .ToListAsync();
        }

        public async Task<Capacitador?> GetByIdAsync(int id)
        {
            return await _context.Capacitadores.FindAsync(id);
        }

        public async Task<Capacitador?> GetByNombreAsync(string nombre)
        {
            return await _context.Capacitadores
                .FirstOrDefaultAsync(c => c.Nombre.ToLower() == nombre.ToLower());
        }

        public async Task<Capacitador> CreateAsync(Capacitador capacitador)
        {
            _context.Capacitadores.Add(capacitador);
            await _context.SaveChangesAsync();
            return capacitador;
        }

        public async Task<Capacitador> UpdateAsync(Capacitador capacitador)
        {
            _context.Entry(capacitador).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return capacitador;
        }

        public async Task DeleteAsync(int id)
        {
            var capacitador = await _context.Capacitadores.FindAsync(id);
            if (capacitador != null)
            {
                _context.Capacitadores.Remove(capacitador);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Capacitadores.AnyAsync(e => e.CapacitadorID == id);
        }
    }
}