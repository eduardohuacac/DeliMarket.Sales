using AutoMapper;
using DeliMarket.Sales.Application.Interface.Persistence;
using MediatR;
using DeliMarket.Sales.Domain.Entities;


namespace DeliMarket.Sales.Application.UseCases.Features.Products.Commands.CreateProduct
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, bool>
    {
        private readonly IApplicationDbContext _applicationDbContext;
        private readonly IMapper _mapper;

        public CreateProductHandler(IApplicationDbContext applicationDbContext, IMapper mapper)
        {
            _applicationDbContext = applicationDbContext;
            _mapper = mapper;
        }
        public async Task<bool> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = _mapper.Map<Product>(request);
            await _applicationDbContext.Products.AddAsync(product, cancellationToken);

            if (await _applicationDbContext.SaveChangesAsync(cancellationToken) > 0)
                return true;
            else
                return false;
        }
    }
}
