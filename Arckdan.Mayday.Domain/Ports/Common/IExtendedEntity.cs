namespace Arckdan.Mayday.Domain.Ports.Common;

public interface IExtendedEntity
{
    #region properties

    public string Id { get; }
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; }

    #endregion
}
