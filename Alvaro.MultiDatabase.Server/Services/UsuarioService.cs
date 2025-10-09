using Alvaro.MultiDatabase.Core.Entities;
using Alvaro.MultiDatabase.Core.Interfaces;

namespace Alvaro.MultiDatabase.Server.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<Usuario> GetUsuarioByEmailAsync(string email)
        {
            return await _usuarioRepository.GetByEmailAsync(email);
        }

        public async Task<IEnumerable<Usuario>> GetByOrganizacionAsync(int organizacionId)
        {
            return await _usuarioRepository.GetByOrganizacionAsync(organizacionId);
        }
    }
}
