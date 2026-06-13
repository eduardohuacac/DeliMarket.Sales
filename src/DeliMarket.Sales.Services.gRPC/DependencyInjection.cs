using DeliMarket.Sales.Services.gRPC.Commons.GlobalException;
using System.Reflection;

namespace DeliMarket.Sales.Services.gRPC
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPresentationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            services.AddGrpc(options =>
            {
                options.Interceptors.Add<GlobalExceptionHandler>();
            });

            services.AddGrpcSwagger();
            return services;
        }
    }
}
