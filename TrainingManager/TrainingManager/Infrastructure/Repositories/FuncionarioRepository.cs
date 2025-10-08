using Microsoft.EntityFrameworkCore;
using TrainingManager.Data;
using TrainingManager.Domain.Entities;
using TrainingManager.Domain.Interfaces;

namespace TrainingManager.Infrastructure.Repositories
{
    public class FuncionarioRepository : IFuncionarioRepository
    {
        private readonly ApplicationDbContext _context;

        public FuncionarioRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Funcionario>> GetAllAsync()
        {
            return await _context.Funcionarios
                .Include(f => f.CapacitacionesFuncionarios)
                    .ThenInclude(cf => cf.Capacitacion)
                .Include(f => f.Solicitudes)
                .Include(f => f.Talleres)
                .ToListAsync();
        }

        public async Task<Funcionario?> GetByIdAsync(int id)
        {
            return await _context.Funcionarios
                .Include(f => f.CapacitacionesFuncionarios)
                    .ThenInclude(cf => cf.Capacitacion)
                .Include(f => f.Solicitudes)
                .Include(f => f.Talleres)
                .FirstOrDefaultAsync(f => f.FuncionarioID == id);
        }

        public async Task<Funcionario?> GetByCedulaAsync(string cedula)
        {
            return await _context.Funcionarios
                .FirstOrDefaultAsync(f => f.Cedula == cedula);
        }

        public async Task<Funcionario> CreateAsync(Funcionario funcionario)
        {
            _context.Funcionarios.Add(funcionario);
            await _context.SaveChangesAsync();
            return funcionario;
        }

        public async Task<Funcionario> UpdateAsync(Funcionario funcionario)
        {
            _context.Entry(funcionario).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return funcionario;
        }

        public async Task DeleteAsync(int id)
        {
            var funcionario = await _context.Funcionarios.FindAsync(id);
            if (funcionario != null)
            {
                _context.Funcionarios.Remove(funcionario);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Funcionarios.AnyAsync(e => e.FuncionarioID == id);
        }

        public async Task<bool> ExistsByCedulaAsync(string cedula)
        {
            return await _context.Funcionarios.AnyAsync(f => f.Cedula == cedula);
        }

        public async Task UpdateRangeAsync(IEnumerable<Funcionario> funcionarios)
        {
            _context.UpdateRange(funcionarios);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Funcionario>> GetWithCapacitacionesAsync()
        {
            return await _context.Funcionarios
                .Include(f => f.CapacitacionesFuncionarios)
                    .ThenInclude(cf => cf.Capacitacion)
                        .ThenInclude(c => c.TipoCapacitacion)
                .ToListAsync();
        }
    }
}