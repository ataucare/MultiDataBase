using Alvaro.MultiDatabase.Model.Entities.Base;

namespace Alvaro.MultiDatabase.Model.Entities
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
