using AutoMapper;
using DeliMarket.Sales.Application.Interface.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DeliMarket.Sales.Application.UseCases.Features.Suppliers.Querys.GetSupplier
{
    public class GetSupplierHandler : IRequestHandler<GetSupplierQuery, GetSupplierResponseDto>
    {
        private readonly IApplicationDbContext _applicationDbContext;
        private readonly IMapper _mapper;

        public GetSupplierHandler(IApplicationDbContext applicationDbContext, IMapper mapper)
        {
            _applicationDbContext = applicationDbContext; 
            _mapper = mapper;
        }
        public async Task<GetSupplierResponseDto> Handle(GetSupplierQuery request, CancellationToken cancellationToken)
        {
            var supplier = await _applicationDbContext.Suppliers.FirstOrDefaultAsync(x => x.Id.Equals(request.Id), cancellationToken); 
            var response = _mapper.Map<GetSupplierResponseDto>(supplier);

            return response;
        }

    }
}