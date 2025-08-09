using Arckdan.Mayday.Common.Contract;
using Arckdan.Mayday.Common.Security;
using Arckdan.Mayday.Services.Contract;
using Arckdan.Mayday.Services.Ldap;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Arckdan.Mayday.IoC.Modules;

public class ApplicationModuleInitializer : IModuleInitializer
{

    /// <summary>
    /// Initialize method to register PostgreSQL context and commands in the service collection.
    /// </summary>
    /// <param name="builder">builder for applications and services in Mayday platform</param>
    public void Initialize(WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<IPasswordEncryption, PasswordEncryption>();
        builder.Services.AddTransient<IAccountLdapService, AccountLdapService>();
    }
}