using System.Data;

namespace Arckdan.Mayday.MySql.Repository;

public sealed class MySqlSession
{
    #region attributes

    private readonly MySqlContext _context;

    #endregion

    #region constructors

    /// <summary>
    /// MySqlSession class constructor
    /// </summary>
    /// <param name="context">database context for mysql</param>
    public MySqlSession(MySqlContext context) => _context = context;

    #endregion

    #region properties

    public IDbConnection Connection => _context.DbConnection;

    #endregion
}