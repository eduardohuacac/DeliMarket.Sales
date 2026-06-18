namespace DeliMarket.Sales.Web.Models;

public class SaleDto
{
    public int Id { get; set; }
    public double MontoTotal { get; set; }
    public int TipoVenta { get; set; }
    public DateTime FechaVenta { get; set; }
}