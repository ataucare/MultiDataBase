using Alvaro.MultiDatabase.Core.Entities.Base;
using Alvaro.MultiDatabase.Core.Interfaces;
using Alvaro.MultiDatabase.SqlServer.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Alvaro.MultiDatabase.SqlServer.Repositories
{
    public class SqlServerGenericRepository<T, TKey> : IGenericRepository<T, TKey>
    where T : Entity<TKey>
    {
        protected readonly SqlServerDatabaseContext _context;
        protected readonly DbSet<T> _dbSet;

        public SqlServerGenericRepository(SqlServerDatabaseContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<T> GetByIdAsync(TKey id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(TKey id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
