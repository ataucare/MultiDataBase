using Alvaro.MultiDatabase.Core.Entities.Base;

namespace Alvaro.MultiDatabase.Core.Interfaces
{
    public interface IGenericRepository<T, TKey> where T : Entity<TKey>
    {
        Task<T> GetByIdAsync(TKey id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(TKey id);
    }
}
