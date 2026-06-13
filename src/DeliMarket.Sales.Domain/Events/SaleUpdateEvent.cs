using DeliMarket.Sales.Domain.Common;
using DeliMarket.Sales.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliMarket.Sales.Domain.Events
{
    public class SaleUpdatedEvent : BaseEvent
    {
        public int Id { get; set; }

        public int ClienteId { get; set; }

        public decimal MontoTotal { get; set; }

        public SaleType TipoVenta { get; set; }

        public DateTime FechaVenta { get; set; }
    }
}
