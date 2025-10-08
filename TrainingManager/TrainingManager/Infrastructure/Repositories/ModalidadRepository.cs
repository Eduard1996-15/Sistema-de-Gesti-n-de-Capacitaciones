using Microsoft.EntityFrameworkCore;
using TrainingManager.Data;
using TrainingManager.Domain.Entities;
using TrainingManager.Domain.Interfaces;

namespace TrainingManager.Infrastructure.Repositories
{
    public class ModalidadRepository : IModalidadRepository
    {
        private readonly ApplicationDbContext _context;

        public ModalidadRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Modalidad>> GetAllAsync()
        {
            return await _context.Modalidades
                .Include(m => m.Capacitaciones)
                .ToListAsync();
        }

        public async Task<Modalidad?> GetByIdAsync(int id)
        {
            return await _context.Modalidades.FindAsync(id);
        }

        public async Task<Modalidad?> GetByNombreAsync(string nombre)
        {
            return await _context.Modalidades
                .FirstOrDefaultAsync(m => m.Nombre.ToLower() == nombre.ToLower());
        }

        public async Task<Modalidad> CreateAsync(Modalidad modalidad)
        {
            _context.Modalidades.Add(modalidad);
            await _context.SaveChangesAsync();
            return modalidad;
        }

        public async Task<Modalidad> UpdateAsync(Modalidad modalidad)
        {
            _context.Entry(modalidad).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return modalidad;
        }

        public async Task DeleteAsync(int id)
        {
            var modalidad = await _context.Modalidades.FindAsync(id);
            if (modalidad != null)
            {
                _context.Modalidades.Remove(modalidad);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Modalidades.AnyAsync(e => e.ModalidadID == id);
        }
    }
}