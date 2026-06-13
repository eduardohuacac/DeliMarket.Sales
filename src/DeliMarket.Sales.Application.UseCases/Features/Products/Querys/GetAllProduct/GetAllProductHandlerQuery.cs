using AutoMapper;
using DeliMarket.Sales.Application.Interface.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DeliMarket.Sales.Application.UseCases.Features.Products.Querys.GetAllProduct
{
    public class GetAllProductHandler : IRequestHandler<GetAllProductQuery, IEnumerable<GetAllProductResponseDto>>
    {
        private readonly IApplicationDbContext _applicationDbContext;
        private readonly IMapper _mapper;

        public GetAllProductHandler(IApplicationDbContext applicationDbContext, IMapper mapper)
        {
            _applicationDbContext = applicationDbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<GetAllProductResponseDto>> Handle(GetAllProductQuery request, CancellationToken cancellationToken)
        {
            var products = await _applicationDbContext.Products
                .ToListAsync(cancellationToken);

            var response = _mapper.Map<IEnumerable<GetAllProductResponseDto>>(products);

            return response;
        }
    }
}