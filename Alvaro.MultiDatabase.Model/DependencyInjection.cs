using Alvaro.MultiDatabase.Model.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Reflection;

namespace Alvaro.MultiDatabase.Model
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddModel(this IServiceCollection services, IConfiguration configuration)
        {
            var dbProvider = configuration["DatabaseProvider"] ?? "SqlServer";
            var migrationsAssembly = Assembly.GetExecutingAssembly().GetName().Name;

            services.AddDbContext<MultiDatabaseContext>(options =>
            {
                switch (dbProvider?.ToLower())
                {
                    case "sqlserver":
                        var sqlServerConnection = configuration.GetConnectionString("DefaultConnection");
                        options.UseSqlServer(sqlServerConnection, sqlOptions =>
                        {
                            sqlOptions.MigrationsAssembly(migrationsAssembly);
                            sqlOptions.MigrationsHistoryTable("__EFMigrationsHistory_SqlServer");
                        });
                        // Configurar para usar snapshot específico de SQL Server
                        options.ReplaceService<IModelCacheKeyFactory, SqlServerModelCacheKeyFactory>();
                        break;
                        
                    case "mysql":
                    case "mariadb":
                        var mysqlConnection = configuration.GetConnectionString("MysqlConnection");
                        options.UseMySql(mysqlConnection, ServerVersion.AutoDetect(mysqlConnection), mysqlOptions =>
                        {
                            mysqlOptions.MigrationsAssembly(migrationsAssembly);
                            mysqlOptions.MigrationsHistoryTable("__EFMigrationsHistory_MySQL");
                        });
                        // Configurar para usar snapshot específico de MySQL
                        options.ReplaceService<IModelCacheKeyFactory, MySqlModelCacheKeyFactory>();
                        break;
                        
                    case "postgres":
                    case "postgresql":
                        var postgresConnection = configuration.GetConnectionString("PostgresConnection");
                        options.UseNpgsql(postgresConnection, npgsqlOptions =>
                        {
                            npgsqlOptions.MigrationsAssembly(migrationsAssembly);
                            npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory_PostgreSQL");
                        });
                        break;
                        
                    default:
                        throw new InvalidOperationException($"Proveedor de base de datos no soportado: {dbProvider}");
                }
            });

            return services;
        }
    }

    // Clases para cache de modelo específico por proveedor - Versión EF Core 8.0
    public class SqlServerModelCacheKeyFactory : IModelCacheKeyFactory
    {
        public object Create(DbContext context, bool designTime) => $"SqlServer_{designTime}";
    }

    public class MySqlModelCacheKeyFactory : IModelCacheKeyFactory
    {
        public object Create(DbContext context, bool designTime) => $"MySQL_{designTime}";
    }
}
