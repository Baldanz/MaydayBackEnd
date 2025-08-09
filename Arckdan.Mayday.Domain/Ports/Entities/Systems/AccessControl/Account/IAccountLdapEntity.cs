namespace Arckdan.Mayday.Domain.Ports.Entities.Systems.AccessControl.Account;

public interface IAccountLdapEntity
{
    #region properties

    public Guid Id { get; }    
    public string AccountLdapUserId { get; }
    public string AccountLdapUserName { get; }
    public string AccountLdapUserSurname { get; }
    public string AccountLdapUserPassword { get; }
    public string AccountLdapUserRole { get; }

    #endregion
}
