using Arckdan.Mayday.Domain.Enums.MessageBroker;

namespace Arckdan.Mayday.Domain.Ports.MessageBroker;

public interface IQueuePublisher<T>
{
    #region methods

    Task PublishAsync(T message, QueueTypeEnum queueType, CancellationToken cancellationToken = default);

    #endregion
}