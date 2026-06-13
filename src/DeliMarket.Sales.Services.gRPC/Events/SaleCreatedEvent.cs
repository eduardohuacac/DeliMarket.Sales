namespace DeliMarket.Sales.Services.gRPC.Events;

public class SaleCreatedEvent
{
    public int SaleId { get; set; }
    public double MontoTotal { get; set; }
    public string TipoVenta { get; set; } = string.Empty;
    public DateTime FechaVenta { get; set; }
}