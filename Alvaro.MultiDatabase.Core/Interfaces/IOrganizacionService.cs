using Alvaro.MultiDatabase.Core.Entities;

namespace Alvaro.MultiDatabase.Core.Interfaces
{
    public interface IOrganizacionService
    {
        Task<IEnumerable<Organizacion>> GetAllOrganizacionesAsync();
        //Task<Organizacion?> GetOrganizacionByIdAsync(int id);
        //Task<IEnumerable<Organizacion>> GetActiveOrganizacionesAsync();
        //Task<Organizacion?> GetWithUsersAndRolesAsync(int id);
        //Task<Organizacion> CreateOrganizacionAsync(Organizacion organizacion);
        //Task UpdateOrganizacionAsync(Organizacion organizacion);
        //Task DeleteOrganizacionAsync(int id);
    }
}