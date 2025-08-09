using Arckdan.Mayday.Domain.Entities.Systems.AccessControl.Account;
using Arckdan.Mayday.Domain.Enums.MessageBroker;
using Arckdan.Mayday.Domain.Ports.Repositories.Sql;
using Arckdan.Mayday.Messaging.Contracts.Systems.AccessControl.Account;
using Arckdan.Mayday.Messaging.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Globalization;
using System.Text;
using System.Threading.Channels;
using NewtonsoftJson = Newtonsoft.Json.JsonConvert;

namespace Arckdan.Mayday.RabbitMQWorker.Consumers
{
    public class AccountLdapConsumer : BackgroundService
    {
        #region attributes

        private readonly IConnectionFactory _factory;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<AccountLdapConsumer> _logger;
        private readonly QueueSettings _rabbitCfg;
        private IConnection _connection;
        private IModel _model;

        #endregion

        #region constructors

        public AccountLdapConsumer(IConnectionFactory factory,
            IServiceScopeFactory scopeFactory,
            IOptions<QueueSettings> rabbitOptions,
            ILogger<AccountLdapConsumer> logger)
        {
            _factory = factory;
            _scopeFactory = scopeFactory;
            _logger = logger;
            _rabbitCfg = rabbitOptions.Value;

            _logger.LogInformation("Tentando conectar ao RabbitMQ em {Uri}", _rabbitCfg.Insert.AmqpUri);

            if (_factory is ConnectionFactory concreteFactory)
            {
                concreteFactory.AutomaticRecoveryEnabled = true;
                concreteFactory.RequestedHeartbeat = TimeSpan.FromSeconds(30);
            }

            const int maxTries = 5;
            for (int i = 0; i <= maxTries; i++)
            {
                try
                {
                    _connection = _factory.CreateConnection();
                    _model = _connection.CreateModel();
                    _logger.LogInformation("RabbitMQ connection stablished");
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning("Tentativa {Tentativa}/{Max} falhou ao conectar: {Erro}",
                        i, maxTries, ex.Message);

                    if (i == maxTries)
                    {
                        _logger.LogCritical("RabbitMQ connection failed after {MaxTries} tries;", maxTries);
                        throw;
                    }

                    Thread.Sleep(TimeSpan.FromSeconds(5));
                }

                var insert = _rabbitCfg.Insert;
                _model.ExchangeDeclare(insert.ExchangeName, ExchangeType.Direct, durable: true);
                _model.QueueDeclare(insert.QueueName.ToString(), durable: true, exclusive: false, autoDelete: false);
                _model.QueueBind(insert.QueueName.ToString(), insert.ExchangeName, insert.RoutingKey);

                var delete = _rabbitCfg.Delete;
                _model.ExchangeDeclare(delete.ExchangeName, ExchangeType.Direct, durable: true);
                _model.QueueDeclare(delete.QueueName.ToString(), durable: true, exclusive: false, autoDelete: false);
                _model.QueueBind(delete.QueueName.ToString(), delete.ExchangeName, delete.RoutingKey);
            }
        }

        #endregion

        #region methods

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Subscribe(_rabbitCfg.Insert.QueueName);
            Subscribe(_rabbitCfg.Delete.QueueName);
            return Task.CompletedTask;
        }

        private void Subscribe(string queueType)
        {
            var consumer = new AsyncEventingBasicConsumer(_model);
            consumer.Received += async (_, ea) =>
            {
                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                _logger.LogInformation("Mensagem recebida da fila {Queue}: {Json}", queueType.ToString(), json);

                try
                {
                    var settings = new JsonSerializerSettings
                    {
                        DateFormatString = "dd/MM/yyyy",
                        Culture = CultureInfo.InvariantCulture
                    };

                    var dto = NewtonsoftJson.DeserializeObject<AccountLdapDto>(json, settings)!;

                    using var scope = _scopeFactory.CreateScope();
                    var repo = scope.ServiceProvider.GetRequiredService<ICommand<AccountLdapEntity>>();
                    var accountLdap = new AccountLdapEntity()
                    {
                        Id = dto.Id,
                        AccountLdapUserId = dto.AccountLdapUserId,
                        AccountLdapUserRole = dto.AccountLdapUserRole
                    };

                    await repo.CreateAsync(accountLdap, CancellationToken.None);

                    _model.BasicAck(ea.DeliveryTag, false);
                    _logger.LogInformation("Insert of Ldap Account processed: {queueType} {Id} {AccountLdapUserId} {AccountLdapUserRole} {CreatedAt}",
                        queueType,
                        dto.Id,
                        dto.AccountLdapUserId,
                        dto.AccountLdapUserRole,
                        dto.CreatedAt.ToString("yyyy-MM-dd"));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro ao processar mensagem '{Message}'", json);
                    _model.BasicNack(ea.DeliveryTag, false, true);
                }
            };

            _model.BasicConsume(queueType.ToString(), autoAck: false, consumer: consumer);
        }

        public override void Dispose()
        {
            _model?.Close();
            _connection?.Close();
            base.Dispose();
        }

        #endregion
    }
}