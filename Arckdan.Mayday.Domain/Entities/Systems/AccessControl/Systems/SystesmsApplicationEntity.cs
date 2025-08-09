using Arckdan.Mayday.Domain.Entities.Common;
using Arckdan.Mayday.Domain.Ports.Common;
using Arckdan.Mayday.Domain.Ports.Entities.Systems.AccessControl.Systems;

namespace Arckdan.Mayday.Domain.Entities.Systems.AccessControl.Systems;

public class SystesmsApplicationEntity : BaseEntity, IExtendedEntity, ISystesmsApplicationEntity
{
	#region properties

	public string SystemApplicationName { get; set; } = string.Empty;
	public string SystemApplicationDescription { get; set; } = string.Empty;
	public string SystemApplicationAcronym { get; set; } = string.Empty;

    #endregion

    #region implementation interface

    string IExtendedEntity.Id => Id.ToString();
    string ISystesmsApplicationEntity.SystemApplicationName => SystemApplicationName;
    string ISystesmsApplicationEntity.SystemApplicationDescription => SystemApplicationDescription;
    string ISystesmsApplicationEntity.SystemApplicationAcronym => SystemApplicationAcronym;
    DateTime IExtendedEntity.CreatedAt => CreatedAt;
    DateTime? IExtendedEntity.UpdatedAt => UpdatedAt;

    #endregion
}
