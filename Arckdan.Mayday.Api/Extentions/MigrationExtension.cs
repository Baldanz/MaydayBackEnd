using Arckdan.Mayday.MySql.Repository;
using Arckdan.Mayday.PostgreSql.Repository;
using Microsoft.EntityFrameworkCore;

namespace Arckdan.Mayday.Api.Extentions;

public static class MigrationExtension
{
    #region methods

    /// <summary>
    /// Applies pending migrations to the PostgreSQL database context.
    /// </summary>
    /// <param name="app">application builder</param>
    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using IServiceScope scope = app.ApplicationServices.CreateScope();
        using PostgreSqlContext dbContextPostgreSql = scope.ServiceProvider.GetRequiredService<PostgreSqlContext>();
        using MySqlContext dbContextMySql = scope.ServiceProvider.GetRequiredService<MySqlContext>();

        dbContextPostgreSql.Database.Migrate();
        dbContextMySql.Database.Migrate();
    }

    #endregion
}