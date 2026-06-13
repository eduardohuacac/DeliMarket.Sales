using DeliMarket.Sales.Application.UseCases.Features.Suppliers.Commands.CreateSupplier;
using DeliMarket.Sales.Application.UseCases.Features.Suppliers.Commands.DeleteSupplier;
using DeliMarket.Sales.Application.UseCases.Features.Suppliers.Commands.UpdateSupplier;
using DeliMarket.Sales.Application.UseCases.Features.Suppliers.Querys.GetAllSupplier;
using DeliMarket.Sales.Application.UseCases.Features.Suppliers.Querys.GetSupplier;
using DeliMarket.Sales.Services.gRPC.Events; // 👈
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeliMarket.Sales.Services.gRPC.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SuppliersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IEventPublisher _eventPublisher; // 👈

    public SuppliersController(IMediator mediator, IEventPublisher eventPublisher) // 👈
    {
        _mediator = mediator;
        _eventPublisher = eventPublisher; // 👈
    }

    /// <summary>Obtiene todos los proveedores</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllSupplierQuery());
        return Ok(result);
    }

    /// <summary>Obtiene un proveedor por ID</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetSupplierQuery { Id = id });
        if (result is null) return NotFound($"No se encontró el proveedor #: {id}");
        return Ok(result);
    }

    /// <summary>Crea un nuevo proveedor</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSupplierCommand command)
    {
        var result = await _mediator.Send(command);

        if (result) // 👈
        {
            _eventPublisher.Publish("supplier-created", new
            {
                SupplierName = command.Name,
                Email = command.Email,
                FechaEvento = DateTime.UtcNow
            });
        }

        return Ok(new { IsSuccess = result, Message = result ? "Registro Exitoso!!!" : "Error al crear el proveedor" });
    }

    /// <summary>Actualiza un proveedor existente</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSupplierCommand command)
    {
        command.Id = id;
        var result = await _mediator.Send(command);
        return Ok(new { IsSuccess = result, Message = result ? "Actualización Exitosa!!!" : "Error al actualizar el proveedor" });
    }

    /// <summary>Elimina un proveedor</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteSupplierCommand { Id = id });
        return Ok(new { IsSuccess = result, Message = result ? "Eliminación Exitosa!!!" : "Error al eliminar el proveedor" });
    }
}