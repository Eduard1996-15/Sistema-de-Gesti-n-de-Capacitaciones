using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TrainingManager.Domain.Entities;
using TrainingManager.Models;

namespace TrainingManager.Data
{
    public class ApplicationDbContext : IdentityDbContext<UsuarioSistema>
    {
        public DbSet<Funcionario> Funcionarios { get; set; }
        public DbSet<Capacitador> Capacitadores { get; set; }
        public DbSet<TipoCapacitacion> TiposCapacitacion { get; set; }
        public DbSet<Modalidad> Modalidades { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Solicitud> Solicitudes { get; set; }
        public DbSet<Capacitacion> Capacitaciones { get; set; }
        public DbSet<UsuarioSistema> UsuariosSistema { get; set; }
        public DbSet<Taller> Talleres { get; set; }
        public DbSet<EstadisticaAnual> EstadisticasAnuales { get; set; }
        public DbSet<CapacitacionFuncionario> CapacitacionesFuncionarios { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Additional model configuration here if needed  
        }
    }
}