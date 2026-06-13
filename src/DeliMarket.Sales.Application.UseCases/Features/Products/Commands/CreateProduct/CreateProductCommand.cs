using DeliMarket.Sales.Domain.Enums;
using MediatR;

namespace DeliMarket.Sales.Application.UseCases.Features.Products.Commands.CreateProduct
{
    public class CreateProductCommand : IRequest<bool>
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
