using OrdersManager.Models;

namespace OrdersManager.Repositories;

public interface IOrderRepository
{
    IEnumerable<Order> GetAll();
    Order Add(Order order);
    bool UpdateStatus(Guid id, OrderStatus status);
    bool Delete(Guid id);
    Order? Get(Guid id);
}