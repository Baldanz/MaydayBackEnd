namespace Arckdan.Mayday.Api.Features.Systems.AccessControl.Account.Ldap.Create;

public class CreateAccountLdapResponse
{
    #region properties

    public Guid Id { get; set; }
    public string AccountLdapUserId { get; set; } = string.Empty;
    public string AccountLdapUserName { get; set; } = string.Empty;
    public string AccountLdapUserRole { get; set; } = string.Empty;

    #endregion
}
