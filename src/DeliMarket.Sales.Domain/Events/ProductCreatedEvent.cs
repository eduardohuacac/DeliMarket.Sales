using DeliMarket.Sales.Domain.Common;
using DeliMarket.Sales.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliMarket.Sales.Domain.Events
{
    public class ProductCreatedEvent:BaseEvent
    {
        public int Id { get; set;  }
        public string NombreProducto { get; set; }
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public ProductType tipoProducto { get; set; }
        public ProductStatus estado { get; set; }

    }
}
