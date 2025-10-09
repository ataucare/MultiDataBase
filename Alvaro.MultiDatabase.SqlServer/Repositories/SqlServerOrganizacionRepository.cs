using Alvaro.MultiDatabase.Core.Entities;
using Alvaro.MultiDatabase.Core.Interfaces;
using Alvaro.MultiDatabase.SqlServer.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Alvaro.MultiDatabase.SqlServer.Repositories
{
    public class SqlServerOrganizacionRepository : SqlServerGenericRepository<Organizacion, int>, IOrganizacionRepository
    {
        public SqlServerOrganizacionRepository(SqlServerDatabaseContext context) : base(context)
        {
        }

        public async Task<Organizacion?> GetWithUsersAndRolesAsync(int id)
        {
            return await _context.Organizacion
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<IEnumerable<Organizacion>> GetActiveOrganizationsAsync()
        {
            return await _dbSet
                .Where(o => !o.Deleted)
                .ToListAsync();
        }
    }
}