using AutoMapper;
using DeliMarket.Sales.Application.Interface.Persistence;
using DeliMarket.Sales.Application.UseCases.Features.Products.Commands.CreateProduct;
using DeliMarket.Sales.Application.UseCases.Features.Products.Querys.GetProduct;
using DeliMarket.Sales.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using DeliMarket.Sales.Tests.Helpers;
using Microsoft.EntityFrameworkCore;

namespace DeliMarket.Sales.Tests;

public class ProductHandlerTests
{
    // ✅ PRUEBA 1 — Crear producto exitosamente
    [Fact]
    public async Task CreateProduct_ShouldReturnTrue_WhenProductIsValid()
    {
        // Arrange
        var mockContext = new Mock<IApplicationDbContext>();
        var mockMapper = new Mock<IMapper>(); // 👈 mock del mapper

        mockContext.Setup(c => c.Products.Add(It.IsAny<Product>()));
        mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(1);

        var handler = new CreateProductHandler(mockContext.Object, mockMapper.Object); // 👈

        var command = new CreateProductCommand
        {
            ProductName = "Manzana",
            Description = "Fruta fresca",
            Price = 2.50m,
            Stock = 100
        };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result);
        mockContext.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    // ✅ PRUEBA 2 — Consultar producto que no existe retorna null
    [Fact]
    public async Task GetProduct_ShouldReturnNull_WhenProductDoesNotExist()
    {
        // Arrange
        var mockContext = new Mock<IApplicationDbContext>();
        var mockMapper = new Mock<IMapper>();

        // Simulamos una lista vacía de productos
        var products = new List<Product>().AsQueryable();

        var mockSet = new Mock<DbSet<Product>>();
        mockSet.As<IAsyncEnumerable<Product>>()
               .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
               .Returns(new TestAsyncEnumerator<Product>(products.GetEnumerator()));

        mockSet.As<IQueryable<Product>>()
               .Setup(m => m.Provider)
               .Returns(new TestAsyncQueryProvider<Product>(products.Provider));

        mockSet.As<IQueryable<Product>>().Setup(m => m.Expression).Returns(products.Expression);
        mockSet.As<IQueryable<Product>>().Setup(m => m.ElementType).Returns(products.ElementType);
        mockSet.As<IQueryable<Product>>().Setup(m => m.GetEnumerator()).Returns(products.GetEnumerator());

        mockContext.Setup(c => c.Products).Returns(mockSet.Object);

        // Cuando el producto no existe, el mapper retorna null
        mockMapper.Setup(m => m.Map<GetProductResponseDto>(null)).Returns((GetProductResponseDto?)null);

        var handler = new GetProductHandler(mockContext.Object, mockMapper.Object);
        var query = new GetProductQuery { Id = 999 };

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Null(result);
    }
}