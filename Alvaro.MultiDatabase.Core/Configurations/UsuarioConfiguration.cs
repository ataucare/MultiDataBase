using Alvaro.MultiDatabase.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Alvaro.MultiDatabase.Core.Configurations
{
    public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            // Configuraciones de la entidad
            builder.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(e => e.Apellido)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(250);

            // Relaciones
            builder.HasOne(u => u.Rol)
                .WithMany()
                .HasForeignKey(u => u.RolId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(u => u.Organizacion)
                .WithMany()
                .HasForeignKey(u => u.OrganizacionId)
                .OnDelete(DeleteBehavior.SetNull);

            // Datos por defecto centralizados
            builder.HasData(
                new Usuario 
                { 
                    Id = 1, 
                    Nombre = "Alvaro", 
                    Apellido = "Taucare", 
                    Email = "ataucare@gmail.com", 
                    RolId = 1, 
                    OrganizacionId = 1, 
                    CreatedDate = DateTime.Now, 
                    Deleted = false 
                }
            );
        }
    }
}