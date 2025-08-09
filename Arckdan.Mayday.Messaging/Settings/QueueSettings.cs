using Arckdan.Mayday.Domain.Enums.MessageBroker;

namespace Arckdan.Mayday.Messaging.Settings;

public class QueueSettings
{
    #region methods

    public RabbitMQSettings GetSettingsFor(QueueTypeEnum queueType)
    {
        return queueType switch
        {
            QueueTypeEnum.Insert => Insert,
            QueueTypeEnum.Delete => Delete,
            _ => throw new ArgumentOutOfRangeException(nameof(queueType), $"Tipo de fila não suportado: {queueType.ToString()}")
        };
    }

    #endregion

    #region properties

    public RabbitMQSettings Insert { get; set; } = new();
    public RabbitMQSettings Delete { get; set; } = new();

    #endregion
}

public class RabbitMQSettings 
{
    #region properties

    public string AmqpUri { get; set; } = string.Empty;
    public string ExchangeName { get; set; } = string.Empty;
    public string QueueName { get; set; } = string.Empty;
    public string RoutingKey { get; set; } = string.Empty;
    public string RetryQueueName { get; set; } = string.Empty;
    public string RetryRoutingKey { get; set; } = string.Empty;

    #endregion
}
