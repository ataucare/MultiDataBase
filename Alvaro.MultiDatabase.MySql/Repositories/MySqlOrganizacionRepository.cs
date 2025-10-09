using Alvaro.MultiDatabase.Core.Entities;
using Alvaro.MultiDatabase.Core.Interfaces;
using Alvaro.MultiDatabase.MySql.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Alvaro.MultiDatabase.MySql.Repositories
{
    public class MySqlOrganizacionRepository : MySqlGenericRepository<Organizacion, int>, IOrganizacionRepository
    {
        public MySqlOrganizacionRepository(MySqlDatabaseContext context) : base(context)
        {
        }

        // Método para obtener organización con usuarios y roles
        public async Task<Organizacion?> GetWithUsersAndRolesAsync(int id)
        {
            return await _context.Organizacion
                .FirstOrDefaultAsync(o => o.Id == id);
            
            // Cuando tengas las propiedades de navegación en Organizacion, puedes usar:
            // return await _context.Organizacion
            //     .Include(o => o.Usuarios)
            //     .Include(o => o.Roles)
            //     .FirstOrDefaultAsync(o => o.Id == id);
        }

        // Método para obtener organizaciones activas (no eliminadas)
        public async Task<IEnumerable<Organizacion>> GetActiveOrganizationsAsync()
        {
            return await _dbSet
                .Where(o => !o.Deleted)
                .ToListAsync();
        }

        // Override GetByIdAsync para incluir lógica específica si es necesario
        public new async Task<Organizacion> GetByIdAsync(int id)
        {
            return await _dbSet.FirstOrDefaultAsync(o => o.Id == id);
        }

        // Override GetAllAsync para obtener solo organizaciones activas
        public new async Task<IEnumerable<Organizacion>> GetAllAsync()
        {
            return await _dbSet
                .Where(o => !o.Deleted)
                .ToListAsync();
        }
    }
}