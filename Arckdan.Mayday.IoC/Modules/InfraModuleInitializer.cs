using Arckdan.Mayday.Domain.Entities.Systems.LandingPage.Leads;
using Arckdan.Mayday.Domain.Ports.MessageBroker;
using Arckdan.Mayday.Domain.Ports.Repositories.Sql;
using Arckdan.Mayday.MySql.Repository;
using Arckdan.Mayday.PostgreSql.Repository;
using Arckdan.Mayday.PostgreSql.Repository.CQRS.Command.LandingPage.Leads;
using Arckdan.Mayday.Services.Ldap;
using Arckdan.Mayday.Messaging.Publishers;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Arckdan.Mayday.Messaging.Settings;
using Arckdan.Mayday.Domain.Entities.Systems.AccessControl.Account;
using Arckdan.Mayday.MySql.Repository.CQRS.Command.AccessControl.Ldap;

namespace Arckdan.Mayday.IoC.Modules;

public class InfraModuleInitializer : IModuleInitializer
{
    #region methods

    /// <summary>
    /// Initialize method to register PostgreSQL context and commands in the service collection.
    /// </summary>
    /// <param name="builder">builder for applications and services in Mayday platform</param>
    public void Initialize(WebApplicationBuilder builder)
    {
        // register the scoped ldap environment
        builder.Services.Configure<AccountLdapSettings>(
            builder.Configuration.GetSection("MaydayLDAP"));

        // register the scoped PostgreSQL database context
        var postgreSqlConnString = builder.Configuration.GetConnectionString("MaydayPostgreSqlConn") ?? throw new InvalidOperationException("Connection string MaydayPostgreSqlConn not found.");
        builder.Services.AddDbContext<PostgreSqlContext>(options =>
            options.UseNpgsql(
                postgreSqlConnString,
                b => b.MigrationsAssembly("Arckdan.Mayday.PostgreSql.Repository")
            )
        );

        builder.Services.AddScoped<DbContext>(provider => provider.GetRequiredService<PostgreSqlContext>());
        builder.Services.AddScoped<PostgreSqlSession>();

        // register the scoped MySql database context
        var mySqlConnString = builder.Configuration.GetConnectionString("MaydayMySqlConn") ?? throw new InvalidOperationException("Connection string MaydayMySqlConn not found.");
        builder.Services.AddDbContext<MySqlContext>(options =>
            options.UseMySql(
                mySqlConnString, ServerVersion.AutoDetect(mySqlConnString),
                b => b.MigrationsAssembly("Arckdan.Mayday.MySql.Repository")
            )
        );
                
        builder.Services.AddScoped<DbContext>(provider => provider.GetRequiredService<MySqlContext>());
        builder.Services.AddScoped<MySqlSession>();

        // register the message broker objects
        builder.Services.AddScoped(typeof(IQueuePublisher<>), typeof(QueuePublisher<>));
        builder.Services.Configure<QueueSettings>(builder.Configuration.GetSection("QueueSettings"));

        // register all the scoped commands
        builder.Services.AddScoped<ICommand<LeadsApplicationEntity>, LeadsApplicationCommand>();
        builder.Services.AddScoped<ICommand<AccountLdapEntity>, AccountLdapCommand>();
    }

    #endregion
}
