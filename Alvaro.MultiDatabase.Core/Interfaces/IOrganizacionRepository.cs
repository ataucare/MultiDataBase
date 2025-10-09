using Alvaro.MultiDatabase.Core.Entities;

namespace Alvaro.MultiDatabase.Core.Interfaces
{
    public interface IOrganizacionRepository : IGenericRepository<Organizacion, int>
    {
        Task<Organizacion?> GetWithUsersAndRolesAsync(int id);
        Task<IEnumerable<Organizacion>> GetActiveOrganizationsAsync();
    }
}