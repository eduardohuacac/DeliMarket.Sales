using DeliMarket.Sales.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliMarket.Sales.Application.UseCases.Features.Sales.Commands.CreateSale
{
    public class CreateSaleCommand: IRequest<bool>
    {
        public int Id { get; set; }

        public decimal MontoTotal { get; set; }

        public SaleType TipoVenta { get; set; }

        public DateTime FechaVenta { get; set; }
    }
}
