using Arckdan.Mayday.Domain.Entities.Systems.LandingPage.Leads;
using AutoMapper;

namespace Arckdan.Mayday.Application.Handlers.Systems.LandingPage.Leads.Create;

public class CreateLeadsApplicationProfile : Profile
{
    #region constructors

    /// <summary>
    /// CreateLeadsApplicationProfile class constrctor
    /// </summary>
    public CreateLeadsApplicationProfile()
	{
        CreateMap<CreateLeadsApplicationCommand, LeadsApplicationEntity>();
        CreateMap<LeadsApplicationEntity, CreateLeadsApplicationResult>();
    }

	#endregion
}
