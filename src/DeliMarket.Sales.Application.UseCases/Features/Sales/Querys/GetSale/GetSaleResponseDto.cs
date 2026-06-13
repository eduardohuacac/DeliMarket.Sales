using DeliMarket.Sales.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliMarket.Sales.Application.UseCases.Features.Sales.Querys.GetSale
{
    public class GetSaleResponseDto
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public decimal MontoTotal { get; set; }
        public SaleType TipoVenta { get; set; }
        public DateTime FechaVenta { get; set; }
    }
}
