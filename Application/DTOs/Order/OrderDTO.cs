using System.ComponentModel.DataAnnotations;
using Pedidos.Domain.Entities;
using Pedidos.Domain.Enum;

namespace Pedidos.Application.DTOs.Order;


public class OrderDTO
{
    public required string Uuid { get; set; }
    public required string Produto { get; set; }
    public required string Cliente { get; set; }
    public OrderStatus Status { get; set; }
    public required decimal Valor { get; set; }
    public required DateTime DataCriacao { get; set; }
    public ICollection<OrderStatusHistory>? StatusHistories { get; set; }
}