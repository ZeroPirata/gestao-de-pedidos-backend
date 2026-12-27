
namespace Pedidos.Application.Interfaces;

public interface IMessageConsumerService
{
    Task ProcessMessagesAsync(CancellationToken stoppingToken);
}