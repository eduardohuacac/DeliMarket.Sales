using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliMarket.Sales.Application.UseCases.Features.Sales.Querys.GetAllSale
{
    public sealed record GetAllSaleQuery: IRequest<IEnumerable<GetAllSaleResponseDto>>
    {
    }
}
