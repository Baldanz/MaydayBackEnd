using Arckdan.Mayday.IoC.Modules;
using Microsoft.AspNetCore.Builder;

namespace Arckdan.Mayday.IoC;

public static class DependencyInjection
{
    #region methods

    public static void RegisterDependencies(this WebApplicationBuilder builder)
    {
        new ApplicationModuleInitializer().Initialize(builder);
        new InfraModuleInitializer().Initialize(builder);
        new ApiModuleInitializer().Initialize(builder);
    }

    #endregion
}