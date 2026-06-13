using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliMarket.Sales.Application.UseCases.Features.Sales.Querys.GetSale
{
    public sealed record class GetSaleQuery: IRequest<GetSaleResponseDto>
    {
        public int Id { get; set; }
    }
}
