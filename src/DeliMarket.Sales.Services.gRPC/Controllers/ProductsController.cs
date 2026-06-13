using AutoMapper;
using Delimarket.Sales.Services.gRPC.Protos;
using DeliMarket.Sales.Application.UseCases.Features.Products.Commands.CreateProduct;
using DeliMarket.Sales.Application.UseCases.Features.Products.Commands.DeleteProduct;
using DeliMarket.Sales.Application.UseCases.Features.Products.Commands.UpdateProduct;
using DeliMarket.Sales.Application.UseCases.Features.Products.Querys.GetAllProduct;
using DeliMarket.Sales.Application.UseCases.Features.Products.Querys.GetProduct;
using DeliMarket.Sales.Services.gRPC.Events; // 👈
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeliMarket.Sales.Services.gRPC.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;
    private readonly IEventPublisher _eventPublisher; // 👈

    public ProductsController(IMediator mediator, IMapper mapper, IEventPublisher eventPublisher) // 👈
    {
        _mediator = mediator;
        _mapper = mapper;
        _eventPublisher = eventPublisher; // 👈
    }

    /// <summary>Obtiene todos los productos</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllProductQuery());
        return Ok(result);
    }

    /// <summary>Obtiene un producto por ID</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetProductQuery { Id = id });
        if (result is null) return NotFound($"No se encontró el producto #: {id}");
        return Ok(result);
    }

    /// <summary>Crea un nuevo producto</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command)
    {
        var result = await _mediator.Send(command);

        if (result) // 👈
        {
            _eventPublisher.Publish("product-created", new
            {
                ProductName = command.ProductName,
                Price = command.Price,
                FechaEvento = DateTime.UtcNow
            });
        }

        return Ok(new { IsSuccess = result, Message = result ? "Registro Exitoso!!!" : "Error al crear el producto" });
    }

    /// <summary>Actualiza un producto existente</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductCommand command)
    {
        command.Id = id;
        var result = await _mediator.Send(command);
        return Ok(new { IsSuccess = result, Message = result ? "Actualización Exitosa!!!" : "Error al actualizar el producto" });
    }

    /// <summary>Elimina un producto</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteProductCommand { Id = id });
        return Ok(new { IsSuccess = result, Message = result ? "Eliminación Exitosa!!!" : "Error al eliminar el producto" });
    }
}