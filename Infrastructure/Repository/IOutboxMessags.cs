using System.Text.Json;
using Pedidos.Application.DTOs.Order;
using Pedidos.Application.Interfaces;
using Pedidos.Domain.Entities;
using Pedidos.Infrastructure.Data;

namespace Pedidos.Infrastructure.Repository;

public class OutboxMessageRepository(ApplicationDbContext context) : IOutboxMessage
{
    private readonly ApplicationDbContext _context = context;

    public async Task AddAsync(OrderMessageDTO message)
    {
        var outboxMessage = new OutboxMessage
        {
            EventType = "OrderCreated",
            Payload = JsonSerializer.Serialize(message)
        };
        await _context.OutboxMessages.AddAsync(outboxMessage);
        await _context.SaveChangesAsync();
    }
}

