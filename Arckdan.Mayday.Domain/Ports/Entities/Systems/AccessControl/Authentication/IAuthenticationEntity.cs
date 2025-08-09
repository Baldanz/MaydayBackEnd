namespace Arckdan.Mayday.Domain.Ports.Entities.Systems.AccessControl.Authentication;

public interface IAuthenticationEntity
{
	#region properties

	public string AuthenticationUserId { get; }
	public string AuthenticationPassword { get; }

    #endregion
}
