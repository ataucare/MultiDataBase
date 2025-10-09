using Alvaro.MultiDatabase.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Alvaro.MultiDatabase.Core.Configurations
{
    public class RolConfiguration : IEntityTypeConfiguration<Rol>
    {
        public void Configure(EntityTypeBuilder<Rol> builder)
        {
            // Configuraciones de la entidad
            builder.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            // Relaciones
            builder.HasOne(r => r.Organizacion)
                .WithMany()
                .HasForeignKey(r => r.OrganizacionId)
                .OnDelete(DeleteBehavior.SetNull);

            // Datos por defecto centralizados
            builder.HasData(
                new Rol { Id = 1, Nombre = "Administrador", OrganizacionId = 1, CreatedDate = DateTime.Now, Deleted = false },
                new Rol { Id = 2, Nombre = "Jefatura", OrganizacionId = 1, CreatedDate = DateTime.Now, Deleted = false },
                new Rol { Id = 3, Nombre = "Asistente Social", OrganizacionId = 1, CreatedDate = DateTime.Now, Deleted = false },
                new Rol { Id = 4, Nombre = "Contador", OrganizacionId = 1, CreatedDate = DateTime.Now, Deleted = false },
                new Rol { Id = 5, Nombre = "Administrativo", OrganizacionId = 1, CreatedDate = DateTime.Now, Deleted = false },
                new Rol { Id = 6, Nombre = "Afiliado", OrganizacionId = 1, CreatedDate = DateTime.Now, Deleted = false }
            );
        }
    }
}