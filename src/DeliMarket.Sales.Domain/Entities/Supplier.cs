using DeliMarket.Sales.Domain.Common;

namespace DeliMarket.Sales.Domain.Entities
{
    public class Supplier : BaseAuditableEntity
    {
        public string Name { get; set; }
        public string DocumentNumber { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

    }
}