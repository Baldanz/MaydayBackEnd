using Arckdan.Mayday.Application.Handlers.Systems.AccessControl.Account.Ldap.Create;
using Arckdan.Mayday.Domain.Entities.Systems.AccessControl.Account;
using AutoMapper;

namespace Arckdan.Mayday.Application.Handle.Systems.AccessControl.Account.Ldap.Create;

public class CreateAccountLdapProfile : Profile
{
    #region constructors

    /// <summary>
    /// CreateAccountLdapProfile class constructor
    /// </summary>
    public CreateAccountLdapProfile()
    {
        CreateMap<CreateAccountLdapCommand, AccountLdapEntity>();
        CreateMap<AccountLdapEntity, CreateAccountLdapResult>();
    }

    #endregion
}
