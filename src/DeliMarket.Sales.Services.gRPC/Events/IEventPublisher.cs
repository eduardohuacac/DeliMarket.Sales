namespace DeliMarket.Sales.Services.gRPC.Events;

public interface IEventPublisher
{
    void Publish<T>(string queueName, T @event);
}