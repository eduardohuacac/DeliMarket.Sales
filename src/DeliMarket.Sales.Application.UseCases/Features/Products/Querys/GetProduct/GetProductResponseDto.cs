using DeliMarket.Sales.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliMarket.Sales.Application.UseCases.Features.Products.Querys.GetProduct
{
    public class GetProductResponseDto
    {
        public string ProductName { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public ProductType productType { get; set; }
        public ProductStatus status { get; set; }
    }
}
