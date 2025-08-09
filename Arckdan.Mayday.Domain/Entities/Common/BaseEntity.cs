namespace Arckdan.Mayday.Domain.Entities.Common;

public class BaseEntity
{
    #region methods

    /// <summary>
    /// gets the id compare to generate id from extended classes
    /// </summary>
    /// <param name="other">BaseEntity Id to compare fro the extended classes</param>
    /// <returns>the generated id</returns>
    public int CompareTo(BaseEntity? other) => other == null ? 1 : other!.Id.CompareTo(Id);

    #endregion

    #region properties

    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; } = null;

    #endregion
}
