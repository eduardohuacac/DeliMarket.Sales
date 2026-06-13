using DeliMarket.Sales.Application.Interface.Persistence;
using DeliMarket.Sales.Domain.Entities;
using DeliMarket.Sales.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using DeliMarket.Sales.Application.Interface;

namespace DeliMarket.Sales.Persistence.Context
{
    public class ApplicationDbContext : DbContext , IApplicationDbContext
    {
        public readonly AuditableEntitySaveChangeInterceptor _auditableEntitySaveChangeInterceptor;
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, AuditableEntitySaveChangeInterceptor auditableEntitySaveChangeInterceptor) : base(options)
        {
            _auditableEntitySaveChangeInterceptor = auditableEntitySaveChangeInterceptor;
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Sale> Sales { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(builder);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.AddInterceptors(_auditableEntitySaveChangeInterceptor);
            optionsBuilder.EnableSensitiveDataLogging();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        public Task<int> SaveChangeAsync(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
