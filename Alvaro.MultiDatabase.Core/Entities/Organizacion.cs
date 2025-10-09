using Alvaro.MultiDatabase.Core.Entities.Base;

namespace Alvaro.MultiDatabase.Core.Entities
{
    public class Organizacion : Entity<int>
    {
        public string Nombre { get; set; }
    }
}
