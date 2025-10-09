using Alvaro.MultiDatabase.Core.Entities;
using Alvaro.MultiDatabase.Core.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Alvaro.MultiDatabase.SqlServer.Persistence
{
    public class SqlServerDatabaseContext : DbContext
    {
        public DbSet<Organizacion> Organizacion { get; set; }
        public DbSet<Rol> Rol { get; set; }
        public DbSet<Usuario> Usuario { get; set; }
        
        public SqlServerDatabaseContext(DbContextOptions<SqlServerDatabaseContext> options) : base(options)
        {
        }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Aplicar configuraciones centralizadas desde Core
            modelBuilder.ApplyConfiguration(new OrganizacionConfiguration());
            modelBuilder.ApplyConfiguration(new RolConfiguration());
            modelBuilder.ApplyConfiguration(new UsuarioConfiguration());
        }
    }
}
