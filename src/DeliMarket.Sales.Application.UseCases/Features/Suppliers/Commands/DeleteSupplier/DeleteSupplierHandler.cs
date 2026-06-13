using AutoMapper;
using DeliMarket.Sales.Application.Interface.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DeliMarket.Sales.Application.UseCases.Features.Suppliers.Commands.DeleteSupplier
{
    public class DeleteSupplierHandler: IRequestHandler<DeleteSupplierCommand, bool>
    {
        private readonly IApplicationDbContext _applicationDbContext;
        private readonly IMapper _mapper;

        public DeleteSupplierHandler(IApplicationDbContext applicationDbContext, IMapper mapper)
        {
            _applicationDbContext = applicationDbContext;
            _mapper = mapper;
        }
        public async Task<bool> Handle(DeleteSupplierCommand request, CancellationToken cancellationToken)
        {
            var supplier = await _applicationDbContext.Suppliers.FirstOrDefaultAsync(x => x.Id.Equals(request.Id), cancellationToken);
            if (supplier is not null)
            {
                _applicationDbContext.Suppliers.Remove(supplier);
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