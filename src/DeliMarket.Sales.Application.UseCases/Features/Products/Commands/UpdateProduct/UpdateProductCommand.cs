using DeliMarket.Sales.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliMarket.Sales.Application.UseCases.Features.Products.Commands.UpdateProduct
{ 
    public class UpdateProductCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public ProductType productType { get; set; }
        public ProductStatus status { get; set; }
    }
}
