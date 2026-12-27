using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Pedidos.Application;
using Pedidos.Infrastructure;
using Pedidos.Infrastructure.Config;
using Pedidos.Infrastructure.Data;
using Pedidos.Worker.Processors;

var builder = Host.CreateApplicationBuilder(args);

PostgresConnection pgConfig = new(builder.Configuration);
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(pgConfig.GetConnectionString()));

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);
builder.Services.AddHostedService<OrderProcessingWorker>();
builder.Services.AddHostedService<OutboxProcessorWorker>();

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("Pedidos.Worker"))
    .WithTracing(tracing => tracing
        .AddConsoleExporter());
var host = builder.Build();
host.Run();