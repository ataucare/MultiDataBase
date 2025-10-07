using Alvaro.MultiDatabase.Model.Entities;
using Microsoft.EntityFrameworkCore;

namespace Alvaro.MultiDatabase.Model.Persistence
{
    public class MultiDatabaseContext : DbContext
    {
        public DbSet<Organizacion> Organizacion { get; set; }
        public DbSet<Rol> Rol { get; set; }
        public DbSet<Usuario> Usuario { get; set; }
        public MultiDatabaseContext(DbContextOptions<MultiDatabaseContext> options) : base(options)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MultiDatabaseContext).Assembly);
        }
    }
}
