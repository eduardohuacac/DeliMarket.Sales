using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace DeliMarket.Sales.Services.gRPC.Events;

public class RabbitMQEventConsumer : BackgroundService
{
    private readonly ILogger<RabbitMQEventConsumer> _logger;
    private const string QueueName = "sale-created";

    public RabbitMQEventConsumer(ILogger<RabbitMQEventConsumer> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            var factory = new ConnectionFactory { HostName = "localhost" };
            var connection = await factory.CreateConnectionAsync();
            var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(queue: QueueName,
                                  durable: false,
                                  exclusive: false,
                                  autoDelete: false,
                                  arguments: null);

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                _logger.LogInformation(
                    "[RabbitMQ] ✅ Evento recibido en '{Queue}': {Message}",
                    QueueName, message);
                return Task.CompletedTask;
            };

            await channel.BasicConsumeAsync(queue: QueueName,
                                  autoAck: true,
                                  consumer: consumer);

            // Mantiene el servicio vivo
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (Exception ex)
        {
            // ✅ Si RabbitMQ no está disponible, loguea y continúa sin caer
            _logger.LogWarning("[RabbitMQ] Consumidor no disponible: {Message}", ex.Message);
        }
    }

    public override void Dispose()
    {
        base.Dispose();
    }
}