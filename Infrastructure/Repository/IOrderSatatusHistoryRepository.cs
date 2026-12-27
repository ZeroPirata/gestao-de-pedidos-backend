using Pedidos.Application.Interfaces;
using Pedidos.Domain.Entities;
using Pedidos.Infrastructure.Data;

namespace Pedidos.Infrastructure.Repository;

public class OrderStatusHistoryRepository(ApplicationDbContext context) : IOrderStatusHistoryRepository
{
    private readonly ApplicationDbContext _context = context;

    public async Task<OrderStatusHistory> AddAsync(OrderStatusHistory orderStatusHistory)
    {
        await _context.OrderStatusHistories.AddAsync(orderStatusHistory);
        await _context.SaveChangesAsync();
        return orderStatusHistory;
    }
}
