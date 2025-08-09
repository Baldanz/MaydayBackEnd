using Arckdan.Mayday.Domain.Enums.MessageBroker;
using Arckdan.Mayday.Domain.Ports.MessageBroker;
using Arckdan.Mayday.Messaging.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace Arckdan.Mayday.Messaging.Publishers;

public class QueuePublisher<T> : IQueuePublisher<T>
{
    #region attributes

    private readonly QueueSettings _settings;
    private readonly ILogger<QueuePublisher<T>> _logger;

    #endregion

    #region constructors

    /// <summary>
    /// QueuePublisher class constructor
    /// </summary>
    /// <param name="settings"></param>
    /// <param name="logger"></param>
    public QueuePublisher(IOptions<QueueSettings> settings, ILogger<QueuePublisher<T>> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    #endregion

    #region methods

    public Task PublishAsync(T message, QueueTypeEnum queueType, CancellationToken cancellationToken = default)
    {
        // Obtém a configuração baseada no tipo de operação (Inclusao ou Exclusao)
        var config = _settings.GetSettingsFor(queueType);

        // Cria uma nova fábrica de conexões RabbitMQ
        var factory = new ConnectionFactory
        {
            Uri = new Uri(config.AmqpUri),
            DispatchConsumersAsync = true
        };

        // Estabelece a conexão e canal
        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        // Garante que o exchange exista
        channel.ExchangeDeclare(
            exchange: config.ExchangeName,
            type: "direct",
            durable: true,
            autoDelete: false
        );

        // Garante que a fila exista
        channel.QueueDeclare(
            queue: config.QueueName.ToString(),
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        // Garante o vínculo entre exchange e fila via routing key
        channel.QueueBind(
            queue: config.QueueName.ToString(),
            exchange: config.ExchangeName,
            routingKey: config.RoutingKey
        );

        // Serializa a mensagem para JSON
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

        // Define as propriedades da mensagem
        var properties = channel.CreateBasicProperties();
        properties.Persistent = true;

        // Publica a mensagem
        channel.BasicPublish(
            exchange: config.ExchangeName,
            routingKey: config.RoutingKey,
            basicProperties: properties,
            body: body
        );

        _logger.LogInformation(
            "Message published on RabbitMQ → Exchange: {Exchange}, RoutingKey: {RoutingKey}",
            config.ExchangeName,
            config.RoutingKey
        );

        return Task.CompletedTask;
    }

    #endregion
}
