using Arckdan.Mayday.Domain.Entities.Systems.LandingPage.Leads;

namespace Arckdan.Mayday.Domain.Ports.Entities.Systems.LandingPage.Leads;

public interface ILeadsApplicationEntity
{
    #region properties

    public string LeadApplicationName { get; }
    public string LeadApplicationSurname { get; }
    public string LeadApplicationWhatsApp { get; }

    #endregion
}
