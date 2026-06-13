using MediatR;

namespace DeliMarket.Sales.Application.UseCases.Features.Sales.Commands.CancelSale
{
    public class CancelSaleCommand: IRequest<bool>
    {
        public int Id { get; set; }
    }
}
