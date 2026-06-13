using AutoMapper;
using DeliMarket.Sales.Application.Interface.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliMarket.Sales.Application.UseCases.Features.Products.Querys.GetProduct
{
    public class GetProductHandler : IRequestHandler<GetProductQuery, GetProductResponseDto>
    {
        private readonly IApplicationDbContext _applicationDbContext;
        private readonly IMapper _mapper;

        public GetProductHandler(IApplicationDbContext applicationDbContext, IMapper mapper)
        {
            _applicationDbContext = applicationDbContext;
            _mapper = mapper;
        }
        public async Task<GetProductResponseDto> Handle(GetProductQuery request, CancellationToken cancellationToken)
        {
            var product = await _applicationDbContext.Products.FirstOrDefaultAsync(x => x.Id.Equals(request.Id), cancellationToken);
            var response = _mapper.Map<GetProductResponseDto>(product);

            return response;
        }

    }
}
