using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using OrdersManager.Application.DTOs;
using OrdersManager.Application.Services;
using OrdersManager.Models;
using OrdersManager.Repositories;

namespace OrdersManager.Tests;

public class OrdersServiceTests
{
    private class FakeRepo : IOrderRepository
    {
        private readonly List<Order> _list = new();
        public IEnumerable<Order> GetAll() => _list;
        public Order Add(Order order) { order.Id = Guid.NewGuid(); _list.Add(order); return order; }
        public bool UpdateStatus(Guid id, OrderStatus status)
        {
            var o = _list.FirstOrDefault(x => x.Id == id);
            if (o == null) return false;
            o.Status = status; return true;
        }
        public bool Delete(Guid id) { var o = _list.FirstOrDefault(x => x.Id == id); if (o==null) return false; _list.Remove(o); return true; }
        public Order? Get(Guid id) => _list.FirstOrDefault(x => x.Id == id);
    }

    [Fact]
    public void Add_Creates_Order()
    {
        var repo = new FakeRepo();
        var svc = new OrdersManager.Application.Services.OrdersService(repo);
        var dto = new OrderDto { ClientName = "T", Amount = 10m, Status = OrderStatus.Pending };
        var created = svc.Add(dto);
        Assert.NotNull(created.Id);
        Assert.Equal("T", created.ClientName);
    }

    [Fact]
    public void UpdateStatus_ReturnsFalse_WhenNotFound()
    {
        var repo = new FakeRepo();
        var svc = new OrdersManager.Application.Services.OrdersService(repo);
        var ok = svc.UpdateStatus(Guid.NewGuid(), OrderStatus.Completed);
        Assert.False(ok);
    }
}
