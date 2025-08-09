using Arckdan.Mayday.Application.Handlers.Systems.LandingPage.Leads.Create;
using AutoMapper;

namespace Arckdan.Mayday.Api.Features.Systems.LandingPage.Leads.Create;

public class CreateLeadsApplicationProfile : Profile
{
    #region constructors

    /// <summary>
    /// CreateLeadsApplicationProfile class constructor
    /// </summary>
    public CreateLeadsApplicationProfile()
    {
        CreateMap<CreateLeadsApplicationRequest, CreateLeadsApplicationCommand>();
        CreateMap<CreateLeadsApplicationResult, CreateLeadsApplicationResponse>();
    }

    #endregion
}
