using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DeliMarket.Sales.Domain.Entities;

namespace DeliMarket.Sales.Persistence.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasPrecision(9, 0)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(t => t.ProductName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(t => t.Description)
                .HasMaxLength(1000)
                .IsRequired();

            builder.Property(t => t.Price)
                .HasPrecision (9,2)
                .IsRequired();

            builder.Property(t => t.Stock)
                .HasPrecision(9, 0)
                .IsRequired();

            builder.Property(t => t.productType)
                .HasMaxLength (2)
                .IsRequired();

            builder.Property(t => t.status)
                .HasMaxLength(1)
                .IsRequired();

            builder.Property(x => x.CreatedBy)
               .HasMaxLength(120)
               .IsRequired();

            builder.Property(x => x.LastModified)
                .IsRequired(false);

            builder.Property(x => x.LastModifiedBy)
                .HasMaxLength(120)
                .IsRequired(false);
        }
    }
}
