using Alvaro.MultiDatabase.Core.Entities;

namespace Alvaro.MultiDatabase.Core.Interfaces
{
    public interface IUsuarioService
    {
        Task<Usuario> GetUsuarioByEmailAsync(string email);
        Task<IEnumerable<Usuario>> GetByOrganizacionAsync(int organizacionId);
        // Más métodos según necesites
    }
}