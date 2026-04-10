using OrdersManager.Application.DTOs;
using OrdersManager.Models;

namespace OrdersManager.Application.Services;

public interface IOrdersService
{
    IEnumerable<OrderDto> GetAll();
    OrderDto Add(OrderDto dto);
    bool UpdateStatus(Guid id, OrderStatus status);
    bool Delete(Guid id);
    OrderDto? Get(Guid id);
}
