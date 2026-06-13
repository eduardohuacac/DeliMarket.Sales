using DeliMarket.Sales.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeliMarket.Sales.Infrastructure.Seeders
{
    public class SupplierSeeders : IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier> builder)
        {
            builder.HasData(
            new Supplier
            {
                Id = 1,
                Name = "Proveedor Central",
                DocumentNumber = "20123456789",
                Phone = "987654321",
                Email = "proveedor@email.com",
                Address = "Lima",
                Created = new DateTime(2026, 1, 1),
                CreatedBy = "system"
            },
            new Supplier
            {
                Id = 2,
                Name = "Proveedor Ariwa",
                DocumentNumber = "20123423223289",
                Phone = "987654323",
                Email = "proveedor2@email.com",
                Address = "Arequipa",
                Created = new DateTime(2026, 1, 1),
                CreatedBy = "system"
            },
            new Supplier
            {
                Id = 3,
                Name = "Proveedor Italia",
                DocumentNumber = "1111123456789",
                Phone = "987234131",
                Email = "proveedorItalia@email.com",
                Address = "Cusco",
                Created = new DateTime(2026, 1, 1),
                CreatedBy = "system"
            }
            );  
            }
        }
    }