using Alvaro.MultiDatabase.Core.Entities;
using Alvaro.MultiDatabase.Core.Interfaces;
using Alvaro.MultiDatabase.MySql.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Alvaro.MultiDatabase.MySql.Repositories
{
    public class MySqlRolRepository : MySqlGenericRepository<Rol, int>, IRolRepository
    {
        public MySqlRolRepository(MySqlDatabaseContext context) : base(context)
        {
        }

        // Override GetByIdAsync to include related entities
        public new async Task<Rol> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(r => r.Organizacion)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        // Override GetAllAsync to include related entities
        public new async Task<IEnumerable<Rol>> GetAllAsync()
        {
            return await _dbSet
                .Include(r => r.Organizacion)
                .ToListAsync();
        }

        // Método específico para obtener roles por organización
        public async Task<IEnumerable<Rol>> GetByOrganizacionAsync(int organizacionId)
        {
            return await _dbSet
                .Include(r => r.Organizacion)
                .Where(r => r.OrganizacionId == organizacionId)
                .ToListAsync();
        }
    }
}