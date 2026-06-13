using AutoMapper;
using Delimarket.Sales.Services.gRPC.Protos;
using DeliMarket.Sales.Application.UseCases.Features.Products.Commands.CreateProduct;
using DeliMarket.Sales.Application.UseCases.Features.Products.Commands.DeleteProduct;
using DeliMarket.Sales.Application.UseCases.Features.Products.Commands.UpdateProduct;
using DeliMarket.Sales.Application.UseCases.Features.Products.Querys.GetAllProduct;
using DeliMarket.Sales.Application.UseCases.Features.Products.Querys.GetProduct;
using Grpc.Core;
using MediatR;
using System.Linq;

namespace Delimarket.Sales.Services.gRPC.Services
{
    public class ProductService : Product.ProductBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public ProductService(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        public override async Task<GetAllProductResponse> GetAllProduct(GetAllProductRequest request, ServerCallContext context)
        {
            var productsDto = await _mediator.Send(new GetAllProductQuery());
            var response = new GetAllProductResponse();
            var serverResponse = new ServerResponse();

            if (productsDto.Any())
            {
                serverResponse.IsSuccess = true;
                serverResponse.Message = "Consulta Exitosa!!!";

                response.Data.AddRange(_mapper.Map<IEnumerable<ProductResponse>>(productsDto));
            }
            else
            {
                serverResponse.Message = "No se encontraron productos!!!";
            }

            response.ServerResponse = serverResponse;

            return response;
        }

        public override async Task<GetProductResponse> GetProduct(GetProductRequest request, ServerCallContext context)
        {
            var productDto = await _mediator.Send(new GetProductQuery() { Id = request.Id });
            var response = new GetProductResponse();
            var serverResponse = new ServerResponse();

            if (productDto is null)
            {
                serverResponse.Message = $"No se encontró el producto #: {request.Id}";
                response.ServerResponse = serverResponse;
                return response;
            }

            response.Data = _mapper.Map<ProductResponse>(productDto);
            serverResponse.IsSuccess = true;
            serverResponse.Message = "Consulta Exitosa!!!";

            response.ServerResponse = serverResponse;

            return response;
        }

        public override async Task<CreateProductResponse> CreateProduct(CreateProductRequest request, ServerCallContext context)
        {
            var command = _mapper.Map<CreateProductCommand>(request);
            var status = await _mediator.Send(command);

            var response = new CreateProductResponse();
            var serverResponse = new ServerResponse();

            if (status.Equals(true))
            {
                var productDto = await _mediator.Send(new GetProductQuery() { Id = request.Id });

                response.Data = _mapper.Map<ProductResponse>(productDto);
                serverResponse.IsSuccess = true;
                serverResponse.Message = "Registro Exitoso!!!";
            }
            else
            {
                serverResponse.Message = $"Errores al crear el producto #: {request.Id}";
            }

            response.ServerResponse = serverResponse;

            return response;
        }

        public override async Task<UpdateProductResponse> UpdateProduct(UpdateProductRequest request, ServerCallContext context)
        {
            var command = _mapper.Map<UpdateProductCommand>(request);
            var status = await _mediator.Send(command);

            var response = new UpdateProductResponse();
            var serverResponse = new ServerResponse();

            if (status.Equals(true))
            {
                var productDto = await _mediator.Send(new GetProductQuery() { Id = request.Id });

                response.Data = _mapper.Map<ProductResponse>(productDto);
                serverResponse.IsSuccess = true;
                serverResponse.Message = "Actualización Exitosa!!!";
            }
            else
            {
                serverResponse.Message = $"Errores al actualizar el producto #: {request.Id}";
            }

            response.ServerResponse = serverResponse;

            return response;
        }

        public override async Task<DeleteProductResponse> DeleteProduct(DeleteProductRequest request, ServerCallContext context)
        {
            var status = await _mediator.Send(new DeleteProductCommand() { Id = request.Id });

            var response = new DeleteProductResponse();
            var serverResponse = new ServerResponse();

            if (status.Equals(true))
            {
                serverResponse.IsSuccess = true;
                serverResponse.Message = "Eliminación Exitosa!!!";
            }
            else
            {
                serverResponse.Message = $"Errores al eliminar el producto #: {request.Id}";
            }

            response.ServerResponse = serverResponse;

            return response;
        }
    }
}