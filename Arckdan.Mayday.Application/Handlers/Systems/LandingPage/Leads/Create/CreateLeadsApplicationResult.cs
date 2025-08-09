namespace Arckdan.Mayday.Application.Handlers.Systems.LandingPage.Leads.Create;

public class CreateLeadsApplicationResult
{
	#region properties

	public Guid Id { get; set; }
    public string LeadApplicationName { get; set; } = string.Empty;
    public string LeadApplicationSurname { get; set; } = string.Empty;
    public long LeadApplicationWhatsApp { get; set; }
    public DateTime CreatedAt { get; set; }

    #endregion
}
