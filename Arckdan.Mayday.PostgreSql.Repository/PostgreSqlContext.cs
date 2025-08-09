using Arckdan.Mayday.Domain.Entities.Systems.LandingPage.Leads;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Arckdan.Mayday.PostgreSql.Repository
{
    public class PostgreSqlContext : DbContext
    {
        #region attributes

        private readonly IDbConnection _dbConnection;

        #endregion

        #region constructors

        /// <summary>
        /// DefaultContext constructor
        /// </summary>
        /// <param name="options">db context options for database setup</param>
        public PostgreSqlContext(DbContextOptions<PostgreSqlContext> options) : base(options)
        {
            _dbConnection = base.Database.GetDbConnection();
        }

        #endregion

        #region methods

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<LeadsApplicationEntity>(a =>
            {
                a.ToTable("LeadsApplication");
                a.HasKey(a => a.Id);
            });

        }

        #endregion

        #region tables

        public DbSet<LeadsApplicationEntity> LeadsApplication { get; set; }

        #endregion

        #region properties

        public IDbConnection DbConnection => _dbConnection;

        #endregion
    }
}
