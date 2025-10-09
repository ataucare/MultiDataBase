using Alvaro.MultiDatabase.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Alvaro.MultiDatabase.Core.Configurations
{
    public class OrganizacionConfiguration : IEntityTypeConfiguration<Organizacion>
    {
        public void Configure(EntityTypeBuilder<Organizacion> builder)
        {
            // Configuraciones de la entidad
            builder.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(200);

            // Datos por defecto centralizados
            builder.HasData(
                new Organizacion { Id = 1, Nombre = "Subsecretaría del delito", CreatedDate = DateTime.Now, Deleted = false },
                new Organizacion { Id = 2, Nombre = "Municipalidad de Coyahique", CreatedDate = DateTime.Now, Deleted = false },
                new Organizacion { Id = 3, Nombre = "Organización 3", CreatedDate = DateTime.Now, Deleted = false },
                new Organizacion { Id = 4, Nombre = "Organización 4", CreatedDate = DateTime.Now, Deleted = false }
            );
        }
    }
}