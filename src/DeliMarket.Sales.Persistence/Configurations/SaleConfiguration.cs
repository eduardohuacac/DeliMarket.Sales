using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DeliMarket.Sales.Domain.Entities;

namespace DeliMarket.Sales.Persistence.Configurations
{
    public class SaleConfiguration : IEntityTypeConfiguration<Sale>
    {
        public void Configure(EntityTypeBuilder<Sale> builder)
        {
            builder.ToTable("Sales");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.MontoTotal)
                   .HasColumnType("decimal(18,2)");

            builder.Property(x => x.FechaVenta)
                   .IsRequired();
        }
    }
}