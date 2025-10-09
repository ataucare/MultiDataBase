using Alvaro.MultiDatabase.Core.Entities;
using Alvaro.MultiDatabase.Core.Interfaces;
using Alvaro.MultiDatabase.SqlServer.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Alvaro.MultiDatabase.SqlServer.Repositories
{
    public class SqlServerRolRepository : SqlServerGenericRepository<Rol, int>, IRolRepository
    {
        public SqlServerRolRepository(SqlServerDatabaseContext context) : base(context)
        {
        }

        // Override para incluir entidades relacionadas
        public new async Task<Rol> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(r => r.Organizacion)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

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
