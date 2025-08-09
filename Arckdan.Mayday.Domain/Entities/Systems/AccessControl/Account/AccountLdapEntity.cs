using Arckdan.Mayday.Domain.Entities.Common;
using Arckdan.Mayday.Domain.Ports.Common;
using Arckdan.Mayday.Domain.Ports.Entities.Systems.AccessControl.Account;

namespace Arckdan.Mayday.Domain.Entities.Systems.AccessControl.Account;

public class AccountLdapEntity : BaseEntity, IExtendedEntity, IAccountLdapEntity
{
    #region properties

    public string AccountLdapUserId { get; set; } = string.Empty;
    public string AccountLdapUserName { get; set; } = string.Empty;
    public string AccountLdapUserSurname { get; set; } = string.Empty;
    public string AccountLdapUserPassword { get; set; } = string.Empty;
    public string AccountLdapUserRole { get; set; } = string.Empty;

    #endregion

    #region interface implementation

    string IExtendedEntity.Id => Id.ToString();
    string IAccountLdapEntity.AccountLdapUserId => AccountLdapUserId;
    string IAccountLdapEntity.AccountLdapUserName => AccountLdapUserName;
    string IAccountLdapEntity.AccountLdapUserSurname => AccountLdapUserSurname;
    string IAccountLdapEntity.AccountLdapUserPassword => AccountLdapUserPassword;
    string IAccountLdapEntity.AccountLdapUserRole => AccountLdapUserRole;
    DateTime IExtendedEntity.CreatedAt => CreatedAt;
    DateTime? IExtendedEntity.UpdatedAt => UpdatedAt;

    #endregion
}
