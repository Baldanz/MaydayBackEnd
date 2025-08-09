namespace Arckdan.Mayday.Application.Handlers.Systems.AccessControl.Account.Ldap.Create;

public class CreateAccountLdapResult
{
    #region properties

    public Guid Id { get; set; }
    public string AccountLdapUserId { get; set; } = string.Empty;
    public string AccountLdapUserName { get; set; } = string.Empty;
    public string AccountLdapUserRole { get; set; } = string.Empty;

    #endregion
}
