namespace Arckdan.Mayday.Services.Ldap;

public class AccountLdapSettings
{
    #region properties
    public string AccountLdapServer { get; set; } = default!;
    public int AccountLdapPort { get; set; }
    public string AccountLdapBaseDn { get; set; } = default!;
    public string AccountLdapUsername { get; set; } = default!;
    public string AccountLdapPassword { get; set; } = default!;

    #endregion
}
