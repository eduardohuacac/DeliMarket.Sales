using AutoMapper;
using DeliMarket.Sales.Application.Interface.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DeliMarket.Sales.Application.UseCases.Features.Sales.Commands.UpdateSale
{
    public class UpdateSaleHandler: IRequestHandler<UpdateSaleCommand, bool>
    {
        private readonly IApplicationDbContext _applicationDbContext;
        private readonly IMapper _mapper;

        public UpdateSaleHandler(IApplicationDbContext applicationDbContext, IMapper mapper)
        {
            _applicationDbContext = applicationDbContext;
            _mapper = mapper;
        }
        public async Task<bool> Handle(UpdateSaleCommand request, CancellationToken cancellationToken)
        {
            var sale = await _applicationDbContext.Sales.FirstOrDefaultAsync(x => x.Id.Equals(request.Id), cancellationToken);
            if (sale is not null)
            {
                sale.ClienteId = request.ClienteId;
                sale.MontoTotal = request.MontoTotal;
                sale.TipoVenta = request.TipoVenta;
                sale.FechaVenta = request.FechaVenta;   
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
