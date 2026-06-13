using AutoMapper;
using Delimarket.Sales.Services.gRPC.Protos;
using DeliMarket.Sales.Application.UseCases.Features.Suppliers.Commands.CreateSupplier;
using DeliMarket.Sales.Application.UseCases.Features.Suppliers.Commands.DeleteSupplier;
using DeliMarket.Sales.Application.UseCases.Features.Suppliers.Commands.UpdateSupplier;
using DeliMarket.Sales.Application.UseCases.Features.Suppliers.Querys.GetAllSupplier;
using DeliMarket.Sales.Application.UseCases.Features.Suppliers.Querys.GetSupplier;
using Grpc.Core;
using MediatR;

namespace Delimarket.Sales.Services.gRPC.Services
{
    public class SupplierService : Supplier.SupplierBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public SupplierService(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        public override async Task<GetAllSupplierResponse> GetAllSupplier(GetAllSupplierRequest request, ServerCallContext context)
        {
            var suppliersDto = await _mediator.Send(new GetAllSupplierQuery());
            var response = new GetAllSupplierResponse();
            var serverResponse = new SupplierServerResponse();

            if (suppliersDto != null && suppliersDto.Any())
            {
                serverResponse.IsSuccess = true;
                serverResponse.Message = "Consulta Exitosa!!!";

                response.Data.AddRange(_mapper.Map<IEnumerable<SupplierResponse>>(suppliersDto));
            }
            else
            {
                serverResponse.Message = "No se encontraron proveedores!!!";
            }

            response.ServerResponse = serverResponse;

            return response;
        }

        public override async Task<GetSupplierResponse> GetSupplier(GetSupplierRequest request, ServerCallContext context)
        {
            var supplierDto = await _mediator.Send(new GetSupplierQuery() { Id = request.Id });
            var response = new GetSupplierResponse();
            var serverResponse = new SupplierServerResponse();

            if (supplierDto is null)
            {
                serverResponse.Message = $"No se encontró el proveedor #: {request.Id}";
                response.ServerResponse = serverResponse;
                return response;
            }

            response.Data = _mapper.Map<SupplierResponse>(supplierDto);
            serverResponse.IsSuccess = true;
            serverResponse.Message = "Consulta Exitosa!!!";

            response.ServerResponse = serverResponse;

            return response;
        }

        public override async Task<CreateSupplierResponse> CreateSupplier(CreateSupplierRequest request, ServerCallContext context)
        {
            var command = _mapper.Map<CreateSupplierCommand>(request);
            var status = await _mediator.Send(command);

            var response = new CreateSupplierResponse();
            var serverResponse = new SupplierServerResponse();

            if (status.Equals(true))
            {
                var supplierDto = await _mediator.Send(new GetSupplierQuery() { Id = request.Id });

                response.Data = _mapper.Map<SupplierResponse>(supplierDto);
                serverResponse.IsSuccess = true;
                serverResponse.Message = "Registro Exitoso!!!";
            }
            else
            {
                serverResponse.Message = $"Errores al crear el proveedor #: {request.Id}";
            }

            response.ServerResponse = serverResponse;

            return response;
        }

        public override async Task<UpdateSupplierResponse> UpdateSupplier(UpdateSupplierRequest request, ServerCallContext context)
        {
            var command = _mapper.Map<UpdateSupplierCommand>(request);
            var status = await _mediator.Send(command);

            var response = new UpdateSupplierResponse();
            var serverResponse = new SupplierServerResponse();

            if (status.Equals(true))
            {
                var supplierDto = await _mediator.Send(new GetSupplierQuery() { Id = request.Id });

                response.Data = _mapper.Map<SupplierResponse>(supplierDto);
                serverResponse.IsSuccess = true;
                serverResponse.Message = "Actualización Exitosa!!!";
            }
            else
            {
                serverResponse.Message = $"Errores al actualizar el proveedor #: {request.Id}";
            }

            response.ServerResponse = serverResponse;

            return response;
        }

        public override async Task<DeleteSupplierResponse> DeleteSupplier(DeleteSupplierRequest request, ServerCallContext context)
        {
            var status = await _mediator.Send(new DeleteSupplierCommand() { Id = request.Id });

            var response = new DeleteSupplierResponse();
            var serverResponse = new SupplierServerResponse();

            if (status.Equals(true))
            {
                serverResponse.IsSuccess = true;
                serverResponse.Message = "Eliminación Exitosa!!!";
            }
            else
            {
                serverResponse.Message = $"Errores al eliminar el proveedor #: {request.Id}";
            }

            response.ServerResponse = serverResponse;

            return response;
        }
    }
}