using Microsoft.Extensions.Logging;
using OrdersManager.Application.DTOs;
using OrdersManager.Models;
using OrdersManager.Repositories;

namespace OrdersManager.Application.Services;

public class OrdersService : IOrdersService
{
    private readonly IOrderRepository _repo;
    private readonly ILogger<OrdersService> _logger;

    public OrdersService(IOrderRepository repo, ILogger<OrdersService> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public IEnumerable<OrderDto> GetAll()
    {
        try
        {
            var items = _repo.GetAll().Select(ToDto).ToList();
            _logger.LogInformation("Retrieved {Count} orders", items.Count);
            return items;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while retrieving all orders");
            throw;
        }
    }

    public OrderDto Add(OrderDto dto)
    {
        try
        {
            _logger.LogInformation("Adding order for client '{ClientName}', amount {Amount}", dto.ClientName, dto.Amount);
            var entity = new Order
            {
                ClientName = dto.ClientName,
                Amount = dto.Amount,
                Status = dto.Status
            };
            var created = _repo.Add(entity);
            var result = ToDto(created);
            _logger.LogInformation("Order created with id {OrderId}", result.Id);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while adding order for client '{ClientName}'", dto.ClientName);
            throw;
        }
    }

    public bool UpdateStatus(Guid id, OrderStatus status)
    {
        try
        {
            _logger.LogInformation("Updating status for order {OrderId} to {Status}", id, status);
            var ok = _repo.UpdateStatus(id, status);
            if (ok)
            {
                _logger.LogInformation("Order {OrderId} status updated to {Status}", id, status);
            }
            else
            {
                _logger.LogWarning("Failed to update status for order {OrderId} to {Status}", id, status);
            }
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating status for order {OrderId}", id);
            throw;
        }
    }

    public bool Delete(Guid id)
    {
        try
        {
            _logger.LogInformation("Deleting order {OrderId}", id);
            var ok = _repo.Delete(id);
            if (ok)
            {
                _logger.LogInformation("Order {OrderId} deleted", id);
            }
            else
            {
                _logger.LogWarning("Failed to delete order {OrderId}", id);
            }
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting order {OrderId}", id);
            throw;
        }
    }

    public OrderDto? Get(Guid id)
    {
        try
        {
            var e = _repo.Get(id);
            if (e is null)
            {
                _logger.LogInformation("Order {OrderId} not found", id);
                return null;
            }
            var dto = ToDto(e);
            _logger.LogInformation("Retrieved order {OrderId}", id);
            return dto;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving order {OrderId}", id);
            throw;
        }
    }

    private static OrderDto ToDto(Order o) => new OrderDto { Id = o.Id, ClientName = o.ClientName, Amount = o.Amount, Status = o.Status };
}
