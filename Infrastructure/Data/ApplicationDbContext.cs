using Microsoft.EntityFrameworkCore;
using Pedidos.Domain.Entities;


namespace Pedidos.Infrastructure.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderStatusHistory> OrderStatusHistories { get; set; }
    public DbSet<OutboxMessage> OutboxMessages { get; set; }
}