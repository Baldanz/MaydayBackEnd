using Arckdan.Mayday.Domain.Ports.Entities.Systems.AccessControl.Authentication;

namespace Arckdan.Mayday.Domain.Entities.Systems.AccessControl.Authentication;

public class AuthenticationEntity : IAuthenticationEntity
{
    #region properties

    public string AuthenticationUserId { get; set; } = string.Empty;
    public string AuthenticationPassword { get; set; } = string.Empty;

    #endregion
}
