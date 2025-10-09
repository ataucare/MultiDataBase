using Alvaro.MultiDatabase.Core.Entities;

namespace Alvaro.MultiDatabase.Core.Interfaces
{
    public interface IUsuarioRepository : IGenericRepository<Usuario, int>
    {
        Task<Usuario> GetByEmailAsync(string email);
        Task<IEnumerable<Usuario>> GetByOrganizacionAsync(int organizacionId);
    }
}
