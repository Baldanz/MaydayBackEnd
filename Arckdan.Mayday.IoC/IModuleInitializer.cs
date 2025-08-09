using Microsoft.AspNetCore.Builder;

namespace Arckdan.Mayday.IoC;

public interface IModuleInitializer
{
    #region methods
    void Initialize(WebApplicationBuilder builder);

    #endregion
}
