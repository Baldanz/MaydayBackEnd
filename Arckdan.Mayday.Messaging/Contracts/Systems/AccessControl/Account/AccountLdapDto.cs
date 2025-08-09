namespace Arckdan.Mayday.Messaging.Contracts.Systems.AccessControl.Account
{
    public class AccountLdapDto
    {
        #region properties

        public Guid Id { get; set; }
        public string AccountLdapUserId { get; set; } = string.Empty;
        public string AccountLdapUserRole { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        #endregion
    }
}
