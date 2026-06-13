using DeliMarket.Sales.Domain.Common;
using DeliMarket.Sales.Domain.Enums;

namespace DeliMarket.Sales.Domain.Entities
{
    public class Sale : BaseAuditableEntity
    {
        public int ClienteId { get; set; }
        public decimal MontoTotal { get; set; }
        public SaleType TipoVenta { get; set; }
        public DateTime FechaVenta { get; set; }

    }
}