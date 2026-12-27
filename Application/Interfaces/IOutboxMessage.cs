using Pedidos.Application.DTOs.Order;
using Pedidos.Domain.Entities;

namespace Pedidos.Application.Interfaces;

public interface IOutboxMessage
{
    Task AddAsync(OrderMessageDTO message);
}
