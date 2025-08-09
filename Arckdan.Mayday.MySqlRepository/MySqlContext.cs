using Arckdan.Mayday.Domain.Entities.Systems.AccessControl.Account;
using Arckdan.Mayday.Domain.Entities.Systems.AccessControl.Systems;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Arckdan.Mayday.MySql.Repository;

public class MySqlContext : DbContext
{
    #region attributes

    private readonly IDbConnection _dbConnection;

    #endregion

    #region constructors

    /// <summary>
    /// MySqlContext constructor
    /// </summary>
    /// <param name="options">db context options for database setup</param>
    public MySqlContext(DbContextOptions<MySqlContext> options) : base(options)
    {
        _dbConnection = base.Database.GetDbConnection();
    }

    #endregion

    #region methods

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AccountLdapEntity>(a =>
        {
            a.ToTable("AccountsLdap");
            a.HasKey(a => a.Id);

            a.Property(a => a.AccountLdapUserId)
                .IsRequired()
                .HasMaxLength(100);

            a.Property(a => a.CreatedAt)
                .IsRequired();

            a.Property(a => a.UpdatedAt);

            a.Ignore(p => p.AccountLdapUserName);
            a.Ignore(p => p.AccountLdapUserSurname);
            a.Ignore(p => p.AccountLdapUserPassword);
            a.Ignore(p => p.AccountLdapUserRole);

        });

        builder.Entity<SystesmsApplicationEntity>(a =>
        {
            a.ToTable("Systems");
            a.HasKey(a => a.Id);
        });

    }

    #endregion

    #region tables

    public DbSet<AccountLdapEntity> AccountsLdap { get; set; }

    public DbSet<SystesmsApplicationEntity> Systems { get; set; }

    #endregion

    #region properties

    public IDbConnection DbConnection => _dbConnection;

    #endregion
}