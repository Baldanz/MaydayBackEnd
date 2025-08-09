using Arckdan.Mayday.Application.Handlers.Systems.AccessControl.Account.Ldap.Create;
using AutoMapper;

namespace Arckdan.Mayday.Api.Features.Systems.AccessControl.Account.Ldap.Create;

public class CreateAccountLdapProfile : Profile
{
    #region constructors

    /// <summary>
    /// CreateAccountLdapProfile class constructor
    /// </summary>
    public CreateAccountLdapProfile()
    {
        CreateMap<CreateAccountLdapRequest, CreateAccountLdapCommand>();
        CreateMap<CreateAccountLdapResult, CreateAccountLdapResponse>();
    }

    #endregion
}
