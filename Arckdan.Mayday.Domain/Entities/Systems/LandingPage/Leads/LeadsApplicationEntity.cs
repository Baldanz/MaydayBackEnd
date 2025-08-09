using Arckdan.Mayday.Domain.Entities.Common;
using Arckdan.Mayday.Domain.Ports.Common;
using Arckdan.Mayday.Domain.Ports.Entities.Systems.LandingPage.Leads;

namespace Arckdan.Mayday.Domain.Entities.Systems.LandingPage.Leads;

public class LeadsApplicationEntity : BaseEntity, IExtendedEntity, ILeadsApplicationEntity
{
    #region properties

    public string LeadApplicationName { get; set; } = string.Empty;
    public string LeadApplicationSurname { get; set; } = string.Empty;
    public long LeadApplicationWhatsApp { get; set; }

    #endregion

    #region interface implementation

    string IExtendedEntity.Id => Id.ToString();
    string ILeadsApplicationEntity.LeadApplicationName => LeadApplicationName;
    string ILeadsApplicationEntity.LeadApplicationSurname => LeadApplicationSurname;
    string ILeadsApplicationEntity.LeadApplicationWhatsApp => LeadApplicationWhatsApp.ToString();
    DateTime IExtendedEntity.CreatedAt => CreatedAt;
    DateTime? IExtendedEntity.UpdatedAt => UpdatedAt;

    #endregion
}