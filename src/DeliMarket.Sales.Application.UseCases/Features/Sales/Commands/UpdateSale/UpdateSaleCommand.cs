using DeliMarket.Sales.Domain.Enums;
using MediatR;

namespace DeliMarket.Sales.Application.UseCases.Features.Sales.Commands.UpdateSale
{
    public class UpdateSaleCommand: IRequest<bool>
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public decimal MontoTotal { get; set; }
        public SaleType TipoVenta { get; set; }
        public DateTime FechaVenta { get; set; }
    }
}
