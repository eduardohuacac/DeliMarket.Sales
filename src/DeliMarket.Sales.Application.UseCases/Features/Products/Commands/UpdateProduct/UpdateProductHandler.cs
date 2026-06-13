using AutoMapper;
using DeliMarket.Sales.Application.Interface.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DeliMarket.Sales.Application.UseCases.Features.Products.Commands.UpdateProduct
{
    public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, bool>
    {
        private readonly IApplicationDbContext _applicationDbContext;
        private readonly IMapper _mapper;

        public UpdateProductHandler(IApplicationDbContext applicationDbContext, IMapper mapper)
        {
            _applicationDbContext = applicationDbContext;
            _mapper = mapper;
        }
        public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _applicationDbContext.Products.FirstOrDefaultAsync(x => x.Id.Equals(request.Id), cancellationToken);
            if (product is not null)
            {
                product.ProductName = request.ProductName;
                product.Description = request.Description;
                product.Price = request.Price;
                product.Stock = request.Stock;
                product.productType = request.productType;
                product.status = request.status;
            }
            if (await _applicationDbContext.SaveChangesAsync(cancellationToken) > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
