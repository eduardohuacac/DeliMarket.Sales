using DeliMarket.Sales.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeliMarket.Sales.Persistence.Seeders
{
    public class ProductSeeders : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasData(
                new Product
                {
                    Id = 1,
                    ProductName = "Apple",
                    Description = "Fresh red apple",
                    Price = 1.20M,
                    Stock = 150,
                    productType = Domain.Enums.ProductType.FRUIT,
                    status = Domain.Enums.ProductStatus.ACTIVE,
                    Created = new DateTime(2026, 1, 1),
                    CreatedBy = "system"
                },
                new Product
                {
                    Id = 2,
                    ProductName = "Milk",
                    Description = "1 liter whole milk",
                    Price = 3.50M,
                    Stock = 80,
                    productType = Domain.Enums.ProductType.DAIRY,
                    status = Domain.Enums.ProductStatus.ACTIVE,
                    Created = new DateTime(2026, 1, 1),
                    CreatedBy = "system"
                },

                new Product
                {
                    Id = 3,
                    ProductName = "Potato Chips",
                    Description = "Salted potato chips snack",
                    Price = 2.75M,
                    Stock = 120,
                    productType = Domain.Enums.ProductType.SNACK,
                    status = Domain.Enums.ProductStatus.ACTIVE,
                    Created = new DateTime(2026, 1, 1),
                    CreatedBy = "system"
                },

                new Product
                {
                    Id = 4,
                    ProductName = "Canned Tuna",
                    Description = "Tuna in water canned food",
                    Price = 4.90M,
                    Stock = 60,
                    productType = Domain.Enums.ProductType.CANNEDFOOD,
                    status = Domain.Enums.ProductStatus.ACTIVE,
                    Created = new DateTime(2026, 1, 1),
                    CreatedBy = "system"
                }
                );
        }
    }
}
