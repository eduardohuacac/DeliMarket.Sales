using MediatR;

namespace DeliMarket.Sales.Application.UseCases.Features.Suppliers.Querys.GetAllSupplier
{
    public sealed record class GetAllSupplierQuery : IRequest<IEnumerable<GetAllSupplierResponseDto>>
    {
    }
}