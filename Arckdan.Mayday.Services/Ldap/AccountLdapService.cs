using Arckdan.Mayday.Common.Contract;
using Arckdan.Mayday.Domain.Ports.Entities.Systems.AccessControl.Account;
using Arckdan.Mayday.Services.Contract;
using Microsoft.Extensions.Options;
using Novell.Directory.Ldap;
using System.Numerics;

namespace Arckdan.Mayday.Services.Ldap;

public class AccountLdapService : IAccountLdapService
{
    #region attributes

    private readonly AccountLdapSettings _settings;
    private readonly IPasswordEncryption _passwordEncryption;

    #endregion

    #region constructor

    /// <summary>
    /// LdapService class constructor
    /// </summary>
    /// <param name="options">ldap settigns</param>
    public AccountLdapService(IOptions<AccountLdapSettings> options,
        IPasswordEncryption passwordEncryption)
    {
        _settings = options.Value;
        _passwordEncryption = passwordEncryption ?? throw new ArgumentNullException(nameof(passwordEncryption));
    }

    #endregion

    #region methods

    /// <summary>
    /// Creates a new user in the LDAP directory with the provided details.
    /// </summary>
    /// <param name="userLogin">user login</param>
    /// <param name="userSurname">user surname</param>
    /// <param name="userName">user name</param>
    /// <param name="userPassword">user password</param>
    /// <param name="userRole">user role</param>
    /// <param name="cancellationToken">cancel operation when an exception is thrown</param>
    public async Task CreateAccountLdap(IAccountLdapEntity p,
        CancellationToken cancellationToken)
    {
        using var conn = new LdapConnection();
        await conn.ConnectAsync(
            _settings.AccountLdapServer, 
            _settings.AccountLdapPort, cancellationToken);
        await conn.BindAsync(
            _settings.AccountLdapUsername, 
            _settings.AccountLdapPassword, cancellationToken);

        var usersOuDn = $"ou=users,{_settings.AccountLdapBaseDn}";
        var userDn = $"uid={p.AccountLdapUserId},{usersOuDn}";

        // Sempre tenta criar a OU — ignora se já existir
        try
        {
            var ouAttributes = new LdapAttributeSet
            {
                new LdapAttribute("objectClass", "organizationalUnit"),
                new LdapAttribute("ou", "users")
            };
            var ouEntry = new LdapEntry(usersOuDn, ouAttributes);
            await conn.AddAsync(ouEntry, cancellationToken);
        }
        catch (LdapException ex) when (ex.ResultCode == LdapException.EntryAlreadyExists)
        {
            // OU já existe, tudo certo
        }

        // Cria o usuário
        var attributes = new LdapAttributeSet
        {
            new LdapAttribute("objectClass", new[] { "inetOrgPerson" }),
            new LdapAttribute("uidNumber", p.Id.ToString()),
            new LdapAttribute("cn", p.AccountLdapUserName),
            new LdapAttribute("sn", p.AccountLdapUserSurname),
            new LdapAttribute("uid", p.AccountLdapUserId),
            new LdapAttribute("userPassword", _passwordEncryption.EncryptPassword(p.AccountLdapUserPassword)),
            new LdapAttribute("title", p.AccountLdapUserRole)
        };

        var entry = new LdapEntry(userDn, attributes);
        await conn.AddAsync(entry, cancellationToken);

        conn.Disconnect();
    }

    /// <summary>
    /// Checks if a user exists in the LDAP directory by their UID.
    /// </summary>
    /// <param name="uid">User ID to be checked in LDAP services</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>Returns the user's attributes if found in LDAP</returns>
    public async Task<Dictionary<string, string>> UserExistsAsync(string uid, CancellationToken cancellationToken)
    {
        var attributes = new Dictionary<string, string>();
        var searchFilter = $"(uid={uid})";
        using var conn = new LdapConnection();

        try
        {
            await conn.ConnectAsync(_settings.AccountLdapServer, _settings.AccountLdapPort, cancellationToken);
            await conn.BindAsync(_settings.AccountLdapUsername, _settings.AccountLdapPassword, cancellationToken);

            var searchResults = await conn.SearchAsync(
                _settings.AccountLdapBaseDn,
                LdapConnection.ScopeSub,
                searchFilter,
                null,
                false,
                cancellationToken
            );

            var entry = await searchResults.NextAsync(cancellationToken);
            if (entry == null)
                return attributes;

            foreach (var attr in entry.GetAttributeSet())
            {
                if (attr != null)
                {
                    attributes[attr.Name] = attr.StringValue;
                }
            }
        }
        catch (LdapException ex) when (ex.ResultCode == LdapException.NoSuchObject)
        {
            return attributes;
        }
        catch (Exception ex)
        {
            cancellationToken.ThrowIfCancellationRequested();
            throw new Exception("Erro ao consultar usuário no LDAP.", ex);
        }
        finally
        {
            conn.Disconnect();
        }

        return attributes;
    }

    #endregion
}