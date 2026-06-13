using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliMarket.Sales.Domain.Common
{
    public abstract class BaseEvent
    {
        public DateTime PublishTime { get; set; }
    }
}
