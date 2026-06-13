using DeliMarket.Sales.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DeliMarket.Sales.Application.Interface.Persistence
{
    public interface IApplicationDbContext
    {
        DbSet <Product> Products { get; set; }
        DbSet<User> Users { get; set; }
        DbSet<Supplier> Suppliers { get; set; }
        DbSet <Sale> Sales { get; set; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
