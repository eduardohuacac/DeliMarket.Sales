using DeliMarket.Sales.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeliMarket.Sales.Infrastructure.Seeders
{
    public class SaleSeeders : IEntityTypeConfiguration<Sale>
    {
        public void Configure(EntityTypeBuilder<Sale> builder)
        {
            builder.HasData(
            new Sale
            {
                Id = 1,
                ClienteId = 13123,
                MontoTotal = 13.43M,
                TipoVenta = Domain.Enums.SaleType.CREDIT,
                FechaVenta = new DateTime(2026, 1, 1),
                Created = new DateTime(2026, 1, 1),
                CreatedBy = "system" 
            },
            new Sale
            {
                Id = 2,
                ClienteId = 1312341223,
                MontoTotal = 1.43M,
                TipoVenta = Domain.Enums.SaleType.COUNT,
                FechaVenta = new DateTime(2026, 1, 1),
                Created = new DateTime(2026, 1, 1),
                CreatedBy = "system"
            },
            new Sale
            {
                Id = 3,
                ClienteId = 1313122223,
                MontoTotal = 139.43M,
                TipoVenta = Domain.Enums.SaleType.ONLINE,
                FechaVenta = new DateTime(2026, 1, 1),
                Created = new DateTime(2026, 1, 1),
                CreatedBy = "system"
            }
            );

        }
    }
}