using AutoMapper;
using DeliMarket.Sales.Application.Interface.Persistence;
using DeliMarket.Sales.Domain.Entities;
using MediatR;

namespace DeliMarket.Sales.Application.UseCases.Features.Suppliers.Commands.CreateSupplier
{
    public class CreateSupplierHandler : IRequestHandler<CreateSupplierCommand, bool>
    {
        private readonly IApplicationDbContext _applicationDbContext;
        private readonly IMapper _mapper;

        public CreateSupplierHandler(IApplicationDbContext applicationDbContext, IMapper mapper)
        {
            _applicationDbContext = applicationDbContext;
            _mapper = mapper;
        }
        public async Task<bool> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
        {
            var supplier = _mapper.Map<Supplier>(request);
            await _applicationDbContext.Suppliers.AddAsync(supplier, cancellationToken);

            if (await _applicationDbContext.SaveChangesAsync(cancellationToken) > 0)
                return true;
            else
                return false;
        }
    }
}


