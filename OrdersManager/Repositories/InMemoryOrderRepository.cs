using System.Collections.Concurrent;
using OrdersManager.Models;

namespace OrdersManager.Repositories;

public class InMemoryOrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<Guid, Order> _orders = new();
    private readonly object _addLock = new();

    public InMemoryOrderRepository()
    {
    }

    public IEnumerable<Order> GetAll() => _orders.Values.ToList();

    public Order Add(Order order)
    {
        lock (_addLock)
        {
            // Generate a new unique id and add the order. Retry if the generated Guid already exists (extremely unlikely).
            do
            {
                order.Id = Guid.NewGuid();
            } while (!_orders.TryAdd(order.Id, order));

            return order;
        }
    }

    public bool UpdateStatus(Guid id, OrderStatus status)
    {
        if (_orders.TryGetValue(id, out var o))
        {
            o.Status = status;
            return true;
        }

        return false;
    }

    public bool Delete(Guid id)
    {
        return _orders.TryRemove(id, out _);
    }

    public Order? Get(Guid id)
    {
        return _orders.TryGetValue(id, out var order) ? order : null;
    }
}