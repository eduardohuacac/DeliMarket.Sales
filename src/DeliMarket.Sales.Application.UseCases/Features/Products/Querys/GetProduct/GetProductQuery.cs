using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliMarket.Sales.Application.UseCases.Features.Products.Querys.GetProduct
{
    public sealed record class GetProductQuery : IRequest<GetProductResponseDto>
    {
        public int Id { get; set; }
    }
}
