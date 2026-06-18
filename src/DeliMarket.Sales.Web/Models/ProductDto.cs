namespace DeliMarket.Sales.Web.Models;

public class ProductDto
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double Price { get; set; }
    public int Stock { get; set; }
    public int ProductType { get; set; }
    public int Status { get; set; }
}