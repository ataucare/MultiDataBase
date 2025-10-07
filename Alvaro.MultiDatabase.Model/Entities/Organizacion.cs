using Alvaro.MultiDatabase.Model.Entities.Base;

namespace Alvaro.MultiDatabase.Model.Entities
{
    public class Organizacion : Entity<int>
    {
        public string Nombre { get; set; }
    }
}
