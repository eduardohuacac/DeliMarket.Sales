using AutoMapper;
using DeliMarket.Sales.Application.Interface.Persistence;
using DeliMarket.Sales.Application.UseCases.Features.Products.Commands.CreateProduct;
using DeliMarket.Sales.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliMarket.Sales.Application.UseCases.Features.Sales.Commands.CreateSale
{
    public class CreateSaleHandler: IRequestHandler<CreateSaleCommand, bool>
    {
        private readonly IApplicationDbContext _applicationDbContext;
        private readonly IMapper _mapper;

        public CreateSaleHandler(IApplicationDbContext applicationDbContext, IMapper mapper)
        {
            _applicationDbContext = applicationDbContext;
            _mapper = mapper;
        }
        public async Task<bool> Handle(CreateSaleCommand request, CancellationToken cancellationToken)
        {
            var sale = _mapper.Map<Sale>(request);
            await _applicationDbContext.Sales.AddAsync(sale, cancellationToken);

            if (await _applicationDbContext.SaveChangesAsync(cancellationToken) > 0)
                return true;
            else
                return false;
        }
    }
}

