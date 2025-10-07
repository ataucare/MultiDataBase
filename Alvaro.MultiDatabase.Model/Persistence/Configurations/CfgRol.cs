using Alvaro.MultiDatabase.Model.Entities;
using Alvaro.MultiDatabase.Model.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Alvaro.MultiDatabase.Model.Persistence.Configurations
{
    public class CfgRol : IEntityTypeConfiguration<Rol>
    {
        public void Configure(EntityTypeBuilder<Rol> builder)
        {
            builder.HasData(
                new Rol { Id = RolEnum.Administrador.Value(), Nombre = "Administrador", OrganizacionId = 1 },
                new Rol { Id = RolEnum.Jefatura.Value(), Nombre = "Jefatura", OrganizacionId = 1 },
                new Rol { Id = RolEnum.AsistenteSocial.Value(), Nombre = "Asistente Social", OrganizacionId = 1 },
                new Rol { Id = RolEnum.Contador.Value(), Nombre = "Contador", OrganizacionId = 1 },
                new Rol { Id = RolEnum.Administrativo.Value(), Nombre = "Administrativo", OrganizacionId = 1 },
                new Rol { Id = RolEnum.Afiliado.Value(), Nombre = "Afiliado", OrganizacionId = 1 }
            );
        }
    }
}
