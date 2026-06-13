using AutoMapper;
using DeliMarket.Sales.Application.Interface.Persistence;
using DeliMarket.Sales.Application.UseCases.Features.Products.Querys.GetProduct;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliMarket.Sales.Application.UseCases.Features.Sales.Querys.GetSale
{
    public class GetSaleHandler : IRequestHandler<GetSaleQuery, GetSaleResponseDto>
    {
        private readonly IApplicationDbContext _applicationDbContext;
        private readonly IMapper _mapper;

        public GetSaleHandler(IApplicationDbContext applicationDbContext, IMapper mapper)
        {
            _applicationDbContext = applicationDbContext;
            _mapper = mapper;
        }
        public async Task<GetSaleResponseDto> Handle(GetSaleQuery request, CancellationToken cancellationToken)
        {
            var sale = await _applicationDbContext.Sales.FirstOrDefaultAsync(x => x.Id.Equals(request.Id), cancellationToken);
            var response = _mapper.Map<GetSaleResponseDto>(sale);

            return response;
        }

    }
}
