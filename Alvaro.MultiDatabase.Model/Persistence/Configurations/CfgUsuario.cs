using Alvaro.MultiDatabase.Model.Entities;
using Alvaro.MultiDatabase.Model.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alvaro.MultiDatabase.Model.Persistence.Configurations
{
    public class CfgUsuario : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.HasData(
                new Usuario
                {
                    Id = 1,
                    Nombre = "Alvaro",
                    Apellido = "Taucare",
                    Email = "ataucare@gmail.com",
                    RolId = RolEnum.Administrador.Value(),
                    OrganizacionId = 1
                }
            );
        }
    }
}
