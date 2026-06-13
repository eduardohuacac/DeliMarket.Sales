using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliMarket.Sales.Application.UseCases.Features.Suppliers.Commands.DeleteSupplier
{
    public class DeleteSupplierCommand: IRequest<bool>
    {
        public int Id { get; set; }
    }
}
