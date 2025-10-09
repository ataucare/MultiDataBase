using Alvaro.MultiDatabase.Core.Interfaces;
using Alvaro.MultiDatabase.SqlServer.Persistence;
using Alvaro.MultiDatabase.SqlServer.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Alvaro.MultiDatabase.SqlServer
{
    public static class SqlServerDependencyInjection
    {
        public static IServiceCollection AddSqlServerRepositories(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<SqlServerDatabaseContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped<IUsuarioRepository, SqlServerUsuarioRepository>();
            services.AddScoped<IRolRepository, SqlServerRolRepository>();
            services.AddScoped<IOrganizacionRepository, SqlServerOrganizacionRepository>(); // Agregar esta línea
            services.AddScoped(typeof(IGenericRepository<,>), typeof(SqlServerGenericRepository<,>));

            return services;
        }
    }
}
