using Alvaro.MultiDatabase.Core.Interfaces;
using Alvaro.MultiDatabase.MySql.Persistence;
using Alvaro.MultiDatabase.MySql.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Alvaro.MultiDatabase.MySql
{
    public static class MySqlDependencyInjection
    {
        public static IServiceCollection AddMySqlRepositories(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("MysqlConnection");

            services.AddDbContext<MySqlDatabaseContext>(options =>
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

            services.AddScoped<IUsuarioRepository, MySqlUsuarioRepository>();
            services.AddScoped<IRolRepository, MySqlRolRepository>();
            services.AddScoped<IOrganizacionRepository, MySqlOrganizacionRepository>(); // Agregar esta línea
            services.AddScoped(typeof(IGenericRepository<,>), typeof(MySqlGenericRepository<,>));

            return services;
        }
    }
}
