using Arckdan.Mayday.Domain.Entities.Systems.AccessControl.Account;
using Arckdan.Mayday.Domain.Ports.Repositories.Sql;

namespace Arckdan.Mayday.MySql.Repository.CQRS.Command.AccessControl.Ldap;

public class AccountLdapCommand : ICommand<AccountLdapEntity>
{
    #region attributes

    private readonly MySqlContext _context;

    #endregion

    #region constructors

    /// <summary>
    /// AccountLdapCommand class constructor
    /// </summary>
    /// <param name="context">database context for access control application</param>
    public AccountLdapCommand(MySqlContext context)
        => _context = context;

    #endregion

    #region methods

    /// <summary>
    /// process the ldap account registration
    /// </summary>
    /// <param name="p">data collection for registration</param>
    /// <param name="cancellationToken">notifies operation to be cancelled in case of exception</param>
    /// <returns>returns the collection of registered data</returns>
    public async Task<AccountLdapEntity> CreateAsync(AccountLdapEntity p, CancellationToken cancellationToken = default)
    {
        await _context.AccountsLdap.AddAsync(p, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return p;
    }

    /// <summary>
    /// process the ldap account update
    /// </summary>
    /// <param name="p">data collection for updating operation</param>
    /// <param name="cancellationToken">notifies operation to be cancelled in case of exception</param>
    /// <returns>returns the collection of registered data</returns>
    public async Task<AccountLdapEntity> UpdateAsync(AccountLdapEntity p, CancellationToken cancellationToken = default)
    {
        _context.AccountsLdap.Update(p);
        await _context.SaveChangesAsync(cancellationToken);
        return p;
    }

    /// <summary>
    /// process the ldap account deletion
    /// </summary>
    /// <param name="p">data collection for updating operation</param>
    /// <param name="cancellationToken">notifies operation to be cancelled in case of exception</param>
    /// <returns>returns delete operation well succeed or not</returns>
    public async Task<bool> DeleteAsync(AccountLdapEntity p, CancellationToken cancellationToken = default)
    {
        _context.AccountsLdap.Remove(p);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    #endregion
}
