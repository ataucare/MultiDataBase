using Alvaro.MultiDatabase.Core.Entities.Base;

namespace Alvaro.MultiDatabase.Core.Entities
{
    public class Usuario : Entity<int>
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public int? RolId { get; set; }
        public Rol? Rol { get; set; }
        public int? OrganizacionId { get; set; }
        public Organizacion? Organizacion { get; set; }
    }
}
