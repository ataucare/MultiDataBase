using Alvaro.MultiDatabase.Core.Entities.Base;

namespace Alvaro.MultiDatabase.Core.Entities
{
    public class Rol : Entity<int>
    {
        public string Nombre { get; set; }
        public int? OrganizacionId { get; set; }
        public Organizacion? Organizacion { get; set; }
    }
}
