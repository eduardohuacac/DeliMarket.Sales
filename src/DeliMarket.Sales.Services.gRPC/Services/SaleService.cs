using AutoMapper;
using Delimarket.Sales.Services.gRPC.Protos;
using DeliMarket.Sales.Application.UseCases.Features.Sales.Commands.CancelSale;
using DeliMarket.Sales.Application.UseCases.Features.Sales.Commands.CreateSale;
using DeliMarket.Sales.Application.UseCases.Features.Sales.Commands.UpdateSale;
using DeliMarket.Sales.Application.UseCases.Features.Sales.Querys.GetAllSale;
using DeliMarket.Sales.Application.UseCases.Features.Sales.Querys.GetSale;
using Grpc.Core;
using MediatR;

namespace Delimarket.Sales.Services.gRPC.Services
{
    public class SaleService : Sale.SaleBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public SaleService(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        public override async Task<GetAllSaleResponse> GetAllSale(GetAllSaleRequest request, ServerCallContext context)
        {
            var salesDto = await _mediator.Send(new GetAllSaleQuery());
            var response = new GetAllSaleResponse();
            var serverResponse = new SaleServerResponse();

            if (salesDto != null && salesDto.Any())
            {
                serverResponse.IsSuccess = true;
                serverResponse.Message = "Consulta Exitosa!!!";

                response.Data.AddRange(_mapper.Map<IEnumerable<SaleResponse>>(salesDto));
            }
            else
            {
                serverResponse.Message = "No se encontraron ventas!!!";
            }

            response.ServerResponse = serverResponse;

            return response;
        }

        public override async Task<GetSaleResponse> GetSale(GetSaleRequest request, ServerCallContext context)
        {
            var saleDto = await _mediator.Send(new GetSaleQuery() { Id = request.Id });
            var response = new GetSaleResponse();
            var serverResponse = new SaleServerResponse();

            if (saleDto is null)
            {
                serverResponse.Message = $"No se encontró la venta #: {request.Id}";
                response.ServerResponse = serverResponse;
                return response;
            }

            response.Data = _mapper.Map<SaleResponse>(saleDto);
            serverResponse.IsSuccess = true;
            serverResponse.Message = "Consulta Exitosa!!!";

            response.ServerResponse = serverResponse;

            return response;
        }

        public override async Task<CreateSaleResponse> CreateSale(CreateSaleRequest request, ServerCallContext context)
        {
            var command = _mapper.Map<CreateSaleCommand>(request);
            var status = await _mediator.Send(command);

            var response = new CreateSaleResponse();
            var serverResponse = new SaleServerResponse();

            if (status.Equals(true))
            {
                var saleDto = await _mediator.Send(new GetSaleQuery() { Id = request.Id });

                response.Data = _mapper.Map<SaleResponse>(saleDto);
                serverResponse.IsSuccess = true;
                serverResponse.Message = "Registro Exitoso!!!";
            }
            else
            {
                serverResponse.Message = $"Errores al crear la venta #: {request.Id}";
            }

            response.ServerResponse = serverResponse;

            return response;
        }

        public override async Task<UpdateSaleResponse> UpdateSale(UpdateSaleRequest request, ServerCallContext context)
        {
            var command = _mapper.Map<UpdateSaleCommand>(request);
            var status = await _mediator.Send(command);

            var response = new UpdateSaleResponse();
            var serverResponse = new SaleServerResponse();

            if (status.Equals(true))
            {
                var saleDto = await _mediator.Send(new GetSaleQuery() { Id = request.Id });

                response.Data = _mapper.Map<SaleResponse>(saleDto);
                serverResponse.IsSuccess = true;
                serverResponse.Message = "Actualización Exitosa!!!";
            }
            else
            {
                serverResponse.Message = $"Errores al actualizar la venta #: {request.Id}";
            }

            response.ServerResponse = serverResponse;

            return response;
        }

        public override async Task<CancelSaleResponse> CancelSale(CancelSaleRequest request, ServerCallContext context)
        {
            var status = await _mediator.Send(new CancelSaleCommand() { Id = request.Id });

            var response = new CancelSaleResponse();
            var serverResponse = new SaleServerResponse();

            if (status.Equals(true))
            {
                serverResponse.IsSuccess = true;
                serverResponse.Message = "Cancelación Exitosa!!!";
            }
            else
            {
                serverResponse.Message = $"Errores al cancelar la venta #: {request.Id}";
            }

            response.ServerResponse = serverResponse;

            return response;
        }
    }
}