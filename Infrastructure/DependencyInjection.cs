using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pedidos.Infrastructure.Data;
using Pedidos.Infrastructure.Config;
using Microsoft.AspNetCore.Hosting;
using Pedidos.Application.Interfaces;
using Pedidos.Infrastructure.Repository;
using Pedidos.Infrastructure.Services;
using Microsoft.Extensions.Hosting;

namespace Pedidos.Infrastructure;


public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddSingleton<IMessageConsumerService, RabbitMqConsumerService>();
        services.AddSingleton<IMessageBusService, RabbitMqBusService>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderStatusHistoryRepository, OrderStatusHistoryRepository>();
        services.AddScoped<IOutboxMessage, OutboxMessageRepository>();
        return services;
    }
}