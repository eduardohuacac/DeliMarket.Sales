using DeliMarket.Sales.Domain.Common;
using DeliMarket.Sales.Domain.Enums;

namespace DeliMarket.Sales.Domain.Entities
{
    public class Product: BaseAuditableEntity
    {
        public string ProductName { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public ProductType productType { get; set; }
        public ProductStatus status { get; set; }
    }
}
