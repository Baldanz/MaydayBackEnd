namespace Arckdan.Mayday.Domain.Ports.Entities.Systems.AccessControl.Systems;

public interface ISystesmsApplicationEntity
{
    #region properties
    string SystemApplicationName { get; }
    string SystemApplicationDescription { get; }
    string SystemApplicationAcronym { get; }

    #endregion
}
