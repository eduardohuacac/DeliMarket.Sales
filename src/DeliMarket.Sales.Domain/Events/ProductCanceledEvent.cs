using DeliMarket.Sales.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliMarket.Sales.Domain.Events
{
    public class ProductCanceledEvent: BaseEvent
    {
        public int Id { get; set; } 
    }
}
