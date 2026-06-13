using AutoMapper;
using DeliMarket.Sales.Application.Interface.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DeliMarket.Sales.Application.UseCases.Features.Sales.Querys.GetAllSale
{
    public class GetAllSaleHandler : IRequestHandler<GetAllSaleQuery, IEnumerable<GetAllSaleResponseDto>>
    {
        private readonly IApplicationDbContext _applicationDbContext;
        private readonly IMapper _mapper;

        public GetAllSaleHandler(IApplicationDbContext applicationDbContext, IMapper mapper)
        {
            _applicationDbContext = applicationDbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<GetAllSaleResponseDto>> Handle(GetAllSaleQuery request, CancellationToken cancellationToken)
        {
            var sales = await _applicationDbContext.Sales
                .ToListAsync(cancellationToken);

            var response = _mapper.Map<IEnumerable<GetAllSaleResponseDto>>(sales);

            return response;
        }
    }
}