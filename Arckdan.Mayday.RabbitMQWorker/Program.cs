using Arckdan.Mayday.Messaging.Consumers;
using Arckdan.Mayday.Messaging.Settings;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

var builder = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((ctx, cfg) =>
    {
        cfg.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
        cfg.AddJsonFile($"appsettings.{ctx.HostingEnvironment.EnvironmentName}.json", optional: true, reloadOnChange: true);
        cfg.AddEnvironmentVariables();
    }).ConfigureServices((ctx, services) =>
    {
        var cfg = ctx.Configuration;

        services.Configure<QueueSettings>(cfg.GetSection("QueueSettings"));
        services.AddSingleton<IConnectionFactory>(sp =>
        {
            var r = sp.GetRequiredService<IOptions<QueueSettings>>().Value;

            return new ConnectionFactory
            {
                Uri = new Uri(r.Insert.AmqpUri),
                DispatchConsumersAsync = true,
                AutomaticRecoveryEnabled = true,
                RequestedHeartbeat = TimeSpan.FromSeconds(30)
            };
        });
        services.AddHostedService<CreateAccountLdapConsumer>();
    })
    .ConfigureLogging(logging =>
    {
        logging.ClearProviders();
        logging.AddConsole();
    })
    .Build();

await builder.RunAsync();