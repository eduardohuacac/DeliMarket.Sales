using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliMarket.Sales.Application.UseCases.Features.Products.Querys.GetAllProduct
{
    public sealed record GetAllProductQuery : IRequest<IEnumerable<GetAllProductResponseDto>>
    {
    }
}
