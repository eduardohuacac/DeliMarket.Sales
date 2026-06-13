using AutoMapper;
using DeliMarket.Sales.Application.Interface.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DeliMarket.Sales.Application.UseCases.Features.Suppliers.Querys.GetAllSupplier
{
    public class GetAllSupplierHandler : IRequestHandler<GetAllSupplierQuery, IEnumerable<GetAllSupplierResponseDto>>
    {
        private readonly IApplicationDbContext _applicationDbContext;
        private readonly IMapper _mapper;

        public GetAllSupplierHandler(IApplicationDbContext applicationDbContext, IMapper mapper)
        {
            _applicationDbContext = applicationDbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<GetAllSupplierResponseDto>> Handle(GetAllSupplierQuery request, CancellationToken cancellationToken)
        {
            var suppliers = await _applicationDbContext.Suppliers
                .ToListAsync(cancellationToken);

            var response = _mapper.Map<IEnumerable<GetAllSupplierResponseDto>>(suppliers);

            return response;
        }
    }
}