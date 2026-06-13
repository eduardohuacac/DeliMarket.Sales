using DeliMarket.Sales.Application.Interface.Persistence;
using DeliMarket.Sales.Application.UseCases.Commons.Behaviors;
using DeliMarket.Sales.Application.UseCases.Features;
using DeliMarket.Sales.Application.UseCases.Features.Sales.Commands.CancelSale;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace DeliMarket.Sales.Application.UseCases
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.AddMediatR(cfg => {
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehaviour<,>));
            });

            return services;
        }
    }
}
