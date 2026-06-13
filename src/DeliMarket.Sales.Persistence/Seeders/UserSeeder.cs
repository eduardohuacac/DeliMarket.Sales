using DeliMarket.Sales.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliMarket.Sales.Persistence.Seeders
{
    public class UserSeeder : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasData(
            new User
            {
                Id = 1,
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Role = "Admin",
                IsActive = true,
                CreatedAt = DateTime.Now,
                Created = DateTime.Now,
                CreatedBy = "system"
            },
            new User
            {
                Id = 2,
                Username = "vendor",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("vendor123"),
                Role = "Vendor",
                IsActive = true,
                CreatedAt = DateTime.Now,
                Created = DateTime.Now,
                CreatedBy = "system"
            });
        }
    }
}