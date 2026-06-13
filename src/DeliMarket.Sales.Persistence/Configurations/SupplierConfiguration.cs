using DeliMarket.Sales.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeliMarket.Sales.Infrastructure.Configurations
{
    public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier> builder)
        {
            builder.ToTable("Suppliers");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(x => x.DocumentNumber)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(x => x.Phone)
                   .HasMaxLength(20);

            builder.Property(x => x.Email)
                   .HasMaxLength(100);

            builder.Property(x => x.Address)
                   .HasMaxLength(200);
        }
    }
}