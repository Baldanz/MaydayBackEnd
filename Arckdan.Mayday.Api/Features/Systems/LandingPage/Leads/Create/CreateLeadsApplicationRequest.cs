namespace Arckdan.Mayday.Api.Features.Systems.LandingPage.Leads.Create;

public class CreateLeadsApplicationRequest
{
    #region properties

    public string LeadApplicationName { get; set; } = string.Empty;
    public string LeadApplicationSurname { get; set; } = string.Empty;
    public long LeadApplicationWhatsApp { get; set; }

    #endregion
}
