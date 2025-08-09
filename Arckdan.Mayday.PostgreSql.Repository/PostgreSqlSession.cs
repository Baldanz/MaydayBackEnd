using System.Data;

namespace Arckdan.Mayday.PostgreSql.Repository;

public sealed class PostgreSqlSession
{
    #region attributes

    private readonly PostgreSqlContext _context;

    #endregion

    #region constructors

    /// <summary>
    /// PostgreSqlSession class contructor
    /// </summary>
    /// <param name="context">database context for postgresql</param>
    public PostgreSqlSession(PostgreSqlContext context) => _context = context;

    #endregion

    #region properties

    public IDbConnection Connection => _context.DbConnection;

    #endregion
}