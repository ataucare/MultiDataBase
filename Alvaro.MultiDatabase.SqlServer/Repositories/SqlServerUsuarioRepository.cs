using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alvaro.MultiDatabase.Core.Interfaces;
using Alvaro.MultiDatabase.Core.Entities;
using Alvaro.MultiDatabase.SqlServer.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Alvaro.MultiDatabase.SqlServer.Repositories
{
    public class SqlServerUsuarioRepository : SqlServerGenericRepository<Usuario, int>, IUsuarioRepository
    {
        public SqlServerUsuarioRepository(SqlServerDatabaseContext context) : base(context)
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

        // Override para incluir entidades relacionadas
        public new async Task<Usuario> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(u => u.Rol)
                .Include(u => u.Organizacion)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public new async Task<IEnumerable<Usuario>> GetAllAsync()
        {
            return await _dbSet
                .Include(u => u.Rol)
                .Include(u => u.Organizacion)
                .ToListAsync();
        }
    }
}
