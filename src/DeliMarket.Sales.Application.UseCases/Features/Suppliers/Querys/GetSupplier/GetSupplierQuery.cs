using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliMarket.Sales.Application.UseCases.Features.Suppliers.Querys.GetSupplier
{
    public sealed record class GetSupplierQuery: IRequest<GetSupplierResponseDto>
    {
        public int Id { get; set; }
    }
}
