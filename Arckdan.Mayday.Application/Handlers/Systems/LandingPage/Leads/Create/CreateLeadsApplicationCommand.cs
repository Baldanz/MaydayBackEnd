using MediatR;

namespace Arckdan.Mayday.Application.Handlers.Systems.LandingPage.Leads.Create;

public record CreateLeadsApplicationCommand : IRequest<CreateLeadsApplicationResult>
{
    #region properties

    public string LeadApplicationName { get; set; } = string.Empty;
    public string LeadApplicationSurname { get; set; } = string.Empty;
    public long LeadApplicationWhatsApp { get; set; }

    #endregion
}
