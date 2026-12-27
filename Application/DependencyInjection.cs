using Microsoft.Extensions.DependencyInjection;
using Pedidos.Application.Handler;

namespace Pedidos.Application;


public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<OrderHandler>();

        return services;
    }
}