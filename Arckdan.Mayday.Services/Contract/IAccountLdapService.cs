using Arckdan.Mayday.Domain.Ports.Entities.Systems.AccessControl.Account;

namespace Arckdan.Mayday.Services.Contract;

public interface IAccountLdapService
{
    #region methods
    Task CreateAccountLdap(IAccountLdapEntity p, CancellationToken cancellationToken);
    Task<Dictionary<string, string>> UserExistsAsync(string uid, CancellationToken cancellationToken);

    #endregion
}
