using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Arckdan.Mayday.IoC.Modules;

public class ApiModuleInitializer : IModuleInitializer
{
    #region methods

    /// <summary>
    /// Initialize method to register PostgreSQL context and commands in the service collection.
    /// </summary>
    /// <param name="builder">builder for applications and services in Mayday platform</param>
    public void Initialize(WebApplicationBuilder builder)
    {
        builder.Services.AddControllers();
        builder.Services.AddHealthChecks();
    }

    #endregion
}
