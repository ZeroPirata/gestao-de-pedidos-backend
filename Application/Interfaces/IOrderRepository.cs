// Dentro do projeto Application
using Pedidos.Application.Common;
using Pedidos.Domain.Entities;
using Pedidos.Domain.Enum;


namespace Pedidos.Application.Interfaces;

public interface IOrderRepository
{
    Task<Order> AddAsync(Order order);
    Task<Order?> GetByUuidAsync(string uuid);
    Task<PaginatedResult<Order>> GetAllAsync(int pageNumber, int pageSize, OrderStatus? status = null);
    Task<Order> UpdateAsync(Order order);
}