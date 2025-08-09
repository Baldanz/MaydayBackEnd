using Arckdan.Mayday.Domain.Entities.Systems.AccessControl.Account;
using Arckdan.Mayday.Domain.Enums.MessageBroker;
using Arckdan.Mayday.Domain.Ports.Repositories.Sql;
using Arckdan.Mayday.Messaging.Contracts.Systems.AccessControl.Account;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using NewtonsoftJson = Newtonsoft.Json.JsonConvert;

namespace Arckdan.Mayday.Messaging.Consumers;

public class CreateAccountLdapConsumer : BackgroundService
{
    #region attributes

    private readonly IConnectionFactory _connectionFactory;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<CreateAccountLdapConsumer> _logger;
    private readonly IModel _model;

    #endregion

    #region constructors

    public CreateAccountLdapConsumer(IConnectionFactory connectionFactory,
        IServiceProvider serviceProvider,
        ILogger<CreateAccountLdapConsumer> logger)
    {
        _connectionFactory = connectionFactory;
        _serviceProvider = serviceProvider;
        _logger = logger;

        var connection = _connectionFactory.CreateConnection();
        _model = connection.CreateModel();
    }

    #endregion

    #region methods

    /// <summary>
    /// execute task 
    /// </summary>
    /// <param name="cancellationToken">notifies operation to be cancelled in case of exception</param>
    /// <returns>returns the accomplished task</returns>
    protected override Task ExecuteAsync(CancellationToken cancellationToken)
        => Task.CompletedTask;

    private void Subscribe(QueueTypeEnum queueType, bool isInsert)
    {
        var consumer = new AsyncEventingBasicConsumer(_model);
        consumer.Received += async (_, ea) =>
        {
            var msg = Encoding.UTF8.GetString(ea.Body.ToArray());
            try
            {
                var dto = NewtonsoftJson.DeserializeObject<AccountLdapDto>(msg)!;

                using var scope = _serviceProvider.CreateScope();
                var repo = scope.ServiceProvider.GetRequiredService<ICommand<AccountLdapEntity>>();

                await repo.CreateAsync(new AccountLdapEntity()
                {
                    Id = dto.Id,
                    AccountLdapUserId = dto.AccountLdapUserId,
                    AccountLdapUserRole = dto.AccountLdapUserRole
                },
                cancellationToken: CancellationToken.None);

                _model.BasicAck(ea.DeliveryTag, false);

                _logger.LogInformation("{Type} processed: {queueType} {Id} {AccountLdapUserId} {AccountLdapUserRole} {CreatedAt}",
                    isInsert ? "Entry" : "Exit",
                    queueType.ToString(),
                    dto.Id,
                    dto.AccountLdapUserId,
                    dto.AccountLdapUserRole,
                    dto.CreatedAt.ToString("yyyy-MM-dd"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro processando fila {Fila}: {Msg}", queueType, msg);
                _model.BasicNack(ea.DeliveryTag, false, requeue: true);
            }
        };
        _model.BasicConsume(queueType.ToString(), autoAck: false, consumer: consumer);
    }

    public override void Dispose()
    {
        _model?.Close();
        base.Dispose();
    }

    #endregion
}