namespace Arckdan.Mayday.Api.Features.Systems.AccessControl.Account.Ldap.Create
{
    public class CreateAccountLdapRequest
    {
        #region properties

        public string AccountLdapUserId { get; set; } = string.Empty;
        public string AccountLdapUserName { get; set; } = string.Empty;
        public string AccountLdapUserSurname { get; set; } = string.Empty;
        public string AccountLdapUserRole { get; set; } = string.Empty;
        public string AccountLdapUserPassword { get; set; } = string.Empty;
        public string AccountLdapUserPasswordConfirm { get; set; } = string.Empty;

        #endregion
    }
}
