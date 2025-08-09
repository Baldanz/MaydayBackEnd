namespace Arckdan.Mayday.Domain.Ports.Repositories.Sql;

public interface ICommand<T> where T : class
{
    #region methods

    Task<T> CreateAsync(T p, CancellationToken cancellationToken = default);
    Task<T> UpdateAsync(T p, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(T p, CancellationToken cancellationToken = default);

    #endregion
}