using Pedidos.Domain.Entities;

namespace Pedidos.Application.Interfaces;

public interface IOrderStatusHistoryRepository
{
    Task<OrderStatusHistory> AddAsync(OrderStatusHistory order);

}
