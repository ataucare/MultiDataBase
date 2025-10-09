using Alvaro.MultiDatabase.Core.Entities;
using Alvaro.MultiDatabase.Core.Interfaces;
using Alvaro.MultiDatabase.MySql.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Alvaro.MultiDatabase.MySql.Repositories
{
    public class MySqlUsuarioRepository : MySqlGenericRepository<Usuario, int>, IUsuarioRepository
    {
        public MySqlUsuarioRepository(MySqlDatabaseContext context) : base(context)
        {
        }

        public async Task<Usuario> GetByEmailAsync(string email)
        {
            return await _dbSet
                .Include(u => u.Rol)
                .Include(u => u.Organizacion)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<IEnumerable<Usuario>> GetByOrganizacionAsync(int organizacionId)
        {
            return await _dbSet
                .Include(u => u.Rol)
                .Include(u => u.Organizacion)
                .Where(u => u.OrganizacionId == organizacionId)
                .ToListAsync();
        }

        // Override GetByIdAsync to include related entities
        public new async Task<Usuario> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(u => u.Rol)
                .Include(u => u.Organizacion)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        // Override GetAllAsync to include related entities
        public new async Task<IEnumerable<Usuario>> GetAllAsync()
        {
            return await _dbSet
                .Include(u => u.Rol)
                .Include(u => u.Organizacion)
                .ToListAsync();
        }
    }
}