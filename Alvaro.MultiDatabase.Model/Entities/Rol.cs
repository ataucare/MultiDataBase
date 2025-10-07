using Alvaro.MultiDatabase.Model.Entities.Base;

namespace Alvaro.MultiDatabase.Model.Entities
{
    public class Rol : Entity<int>
    {
        public string Nombre { get; set; }
        public int? OrganizacionId { get; set; }
        public Organizacion? Organizacion { get; set; }
    }
}
