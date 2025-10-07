using Alvaro.MultiDatabase.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Alvaro.MultiDatabase.Model.Persistence.Configurations
{
    public class CfgOrganizacion : IEntityTypeConfiguration<Organizacion>
    {
        public void Configure(EntityTypeBuilder<Organizacion> builder)
        {
            builder.HasData(new Organizacion { Id = 1, Nombre = "Subsecretaría del delito" });
            builder.HasData(new Organizacion { Id = 2, Nombre = "Municipalidad de Coyahique" });
            builder.HasData(new Organizacion { Id = 3, Nombre = "Organizacion 3" });
            builder.HasData(new Organizacion { Id = 4, Nombre = "Organizacion 4" });
        }
    }
}
