using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace DeliMarket.Sales.Services.gRPC.Events;

public class RabbitMQEventPublisher : IEventPublisher
{
    public void Publish<T>(string queueName, T @event)
    {
        try
        {
            var factory = new ConnectionFactory { HostName = "localhost" };
            using var connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
            using var channel = connection.CreateChannelAsync().GetAwaiter().GetResult();

            channel.QueueDeclareAsync(queue: queueName, durable: false,
                exclusive: false, autoDelete: false, arguments: null)
                .GetAwaiter().GetResult();

            var message = JsonSerializer.Serialize(@event);
            var body = Encoding.UTF8.GetBytes(message);

            channel.BasicPublishAsync(exchange: "", routingKey: queueName, body: body)
                .GetAwaiter().GetResult();

            Console.WriteLine($"[RabbitMQ] Evento publicado en '{queueName}': {message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[RabbitMQ] No se pudo publicar el evento: {ex.Message}");
        }
    }
}