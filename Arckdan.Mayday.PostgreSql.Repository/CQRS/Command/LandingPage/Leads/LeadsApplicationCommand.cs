using Arckdan.Mayday.Domain.Entities.Systems.LandingPage.Leads;
using Arckdan.Mayday.Domain.Ports.Repositories.Sql;

namespace Arckdan.Mayday.PostgreSql.Repository.CQRS.Command.LandingPage.Leads;

public class LeadsApplicationCommand : ICommand<LeadsApplicationEntity>
{
    #region attributes

    private readonly PostgreSqlContext _context;

    #endregion

    #region constructors

    /// <summary>
    /// LeadsApplicationCommand class constructor
    /// </summary>
    /// <param name="context">database context for main application</param>
    public LeadsApplicationCommand(PostgreSqlContext context)
        => _context = context;

    #endregion

    #region methods

    /// <summary>
    /// process the leads registration
    /// </summary>
    /// <param name="p">data collection for registration</param>
    /// <param name="cancellationToken">notifies operation to be cancelled in case of exception</param>
    /// <returns>returns the collection of registered data</returns>
    public async Task<LeadsApplicationEntity> CreateAsync(LeadsApplicationEntity p, CancellationToken cancellationToken = default)
    {
        await _context.LeadsApplication.AddAsync(p, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return p;
    }

    /// <summary>
    /// process the leads data update
    /// </summary>
    /// <param name="p">data collection for updating operation</param>
    /// <param name="cancellationToken">notifies operation to be cancelled in case of exception</param>
    /// <returns>returns the collection of registered data</returns>
    public async Task<LeadsApplicationEntity> UpdateAsync(LeadsApplicationEntity p, CancellationToken cancellationToken = default)
    {
        _context.LeadsApplication.Update(p);
        await _context.SaveChangesAsync(cancellationToken);
        return p;
    }

    /// <summary>
    /// process the leads deletion
    /// </summary>
    /// <param name="p">data collection for updating operation</param>
    /// <param name="cancellationToken">notifies operation to be cancelled in case of exception</param>
    /// <returns>returns delete operation well succeed or not</returns>
    public async Task<bool> DeleteAsync(LeadsApplicationEntity p, CancellationToken cancellationToken = default)
    {
        _context.LeadsApplication.Remove(p);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    #endregion
}