using Microsoft.EntityFrameworkCore;
using TrainingManager.Data;
using TrainingManager.Domain.Entities;
using TrainingManager.Domain.Interfaces;

namespace TrainingManager.Infrastructure.Repositories
{
    public class SolicitudRepository : ISolicitudRepository
    {
        private readonly ApplicationDbContext _context;

        public SolicitudRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Solicitud>> GetAllAsync()
        {
            return await _context.Solicitudes
                .Include(s => s.Funcionario)
                .Include(s => s.Capacitaciones)
                .ToListAsync();
        }

        public async Task<Solicitud?> GetByIdAsync(int id)
        {
            return await _context.Solicitudes.FindAsync(id);
        }

        public async Task<Solicitud?> GetByIdWithRelationsAsync(int id)
        {
            return await _context.Solicitudes
                .Include(s => s.Funcionario)
                .Include(s => s.Capacitaciones)
                .FirstOrDefaultAsync(s => s.SolicitudID == id);
        }

        public async Task<Solicitud> CreateAsync(Solicitud solicitud)
        {
            _context.Solicitudes.Add(solicitud);
            await _context.SaveChangesAsync();
            return solicitud;
        }

        public async Task<Solicitud> UpdateAsync(Solicitud solicitud)
        {
            _context.Entry(solicitud).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return solicitud;
        }

        public async Task DeleteAsync(int id)
        {
            var solicitud = await _context.Solicitudes.FindAsync(id);
            if (solicitud != null)
            {
                _context.Solicitudes.Remove(solicitud);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Solicitudes.AnyAsync(e => e.SolicitudID == id);
        }

        public async Task<IEnumerable<Solicitud>> GetByFuncionarioIdAsync(int funcionarioId)
        {
            return await _context.Solicitudes
                .Include(s => s.Funcionario)
                .Include(s => s.Capacitaciones)
                .Where(s => s.FuncionarioID == funcionarioId)
                .ToListAsync();
        }
    }
}