using AutoMapper;
using DeliMarket.Sales.Application.Interface.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DeliMarket.Sales.Application.UseCases.Features.Products.Commands.DeleteProduct
{
    public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, bool>
    {
        private readonly IApplicationDbContext _applicationDbContext;
        private readonly IMapper _mapper;

        public DeleteProductHandler(IApplicationDbContext applicationDbContext, IMapper mapper)
        {
            _applicationDbContext = applicationDbContext;
            _mapper = mapper;
        }
        public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _applicationDbContext.Products.FirstOrDefaultAsync(x => x.Id.Equals(request.Id), cancellationToken);
            if (product is not null)
            {
                _applicationDbContext.Products.Remove(product);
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