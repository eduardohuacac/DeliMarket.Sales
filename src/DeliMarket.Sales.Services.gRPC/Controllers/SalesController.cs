using DeliMarket.Sales.Application.UseCases.Features.Sales.Commands.CancelSale;
using DeliMarket.Sales.Application.UseCases.Features.Sales.Commands.CreateSale;
using DeliMarket.Sales.Application.UseCases.Features.Sales.Commands.UpdateSale;
using DeliMarket.Sales.Application.UseCases.Features.Sales.Querys.GetAllSale;
using DeliMarket.Sales.Application.UseCases.Features.Sales.Querys.GetSale;
using DeliMarket.Sales.Services.gRPC.Events;  // 👈 agrega este using
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeliMarket.Sales.Services.gRPC.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SalesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IEventPublisher _eventPublisher; // 👈

    public SalesController(IMediator mediator, IEventPublisher eventPublisher)
    {
        _mediator = mediator;
        _eventPublisher = eventPublisher; // 👈
    }

    /// <summary>Obtiene todas las ventas</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllSaleQuery());
        return Ok(result);
    }

    /// <summary>Obtiene una venta por ID</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetSaleQuery { Id = id });
        if (result is null) return NotFound($"No se encontró la venta #: {id}");
        return Ok(result);
    }

    /// <summary>Crea una nueva venta</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSaleCommand command)
    {
        var result = await _mediator.Send(command);

        if (result)
        {
       
            _eventPublisher.Publish("sale-created", new SaleCreatedEvent
            {
                SaleId = command.Id,
                MontoTotal = (double)command.MontoTotal, 
                TipoVenta = command.TipoVenta.ToString(),
                FechaVenta = DateTime.UtcNow
            });
        }

        return Ok(new { IsSuccess = result, Message = result ? "Registro Exitoso!!!" : "Error al crear la venta" });
    }

    /// <summary>Actualiza una venta existente</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSaleCommand command)
    {
        command.Id = id;
        var result = await _mediator.Send(command);
        return Ok(new { IsSuccess = result, Message = result ? "Actualización Exitosa!!!" : "Error al actualizar la venta" });
    }

    /// <summary>Cancela una venta</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await _mediator.Send(new CancelSaleCommand { Id = id });
        return Ok(new { IsSuccess = result, Message = result ? "Cancelación Exitosa!!!" : "Error al cancelar la venta" });
    }
}