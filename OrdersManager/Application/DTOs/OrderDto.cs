using System.ComponentModel.DataAnnotations;
using OrdersManager.Models;

namespace OrdersManager.Application.DTOs;

public class OrderDto
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "ClientName is required.")]
    public string ClientName { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }

    public OrderStatus Status { get; set; }
}
