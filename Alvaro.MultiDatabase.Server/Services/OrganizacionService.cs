using Alvaro.MultiDatabase.Core.Entities;
using Alvaro.MultiDatabase.Core.Interfaces;

namespace Alvaro.MultiDatabase.Server.Services
{
    public class OrganizacionService : IOrganizacionService
    {
        private readonly IOrganizacionRepository _organizacionRepository;

        public OrganizacionService(IOrganizacionRepository organizacionRepository)
        {
            _organizacionRepository = organizacionRepository;
        }

        public async Task<IEnumerable<Organizacion>> GetAllOrganizacionesAsync()
        {
            return await _organizacionRepository.GetAllAsync();
        }

        public async Task<Organizacion?> GetOrganizacionByIdAsync(int id)
        {
            return await _organizacionRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Organizacion>> GetActiveOrganizacionesAsync()
        {
            return await _organizacionRepository.GetActiveOrganizationsAsync();
        }

        public async Task<Organizacion?> GetWithUsersAndRolesAsync(int id)
        {
            return await _organizacionRepository.GetWithUsersAndRolesAsync(id);
        }

        public async Task<Organizacion> CreateOrganizacionAsync(Organizacion organizacion)
        {
            organizacion.CreatedDate = DateTime.Now;
            organizacion.Deleted = false;
            return await _organizacionRepository.AddAsync(organizacion);
        }

        public async Task UpdateOrganizacionAsync(Organizacion organizacion)
        {
            await _organizacionRepository.UpdateAsync(organizacion);
        }

        public async Task DeleteOrganizacionAsync(int id)
        {
            await _organizacionRepository.DeleteAsync(id);
        }
    }
}