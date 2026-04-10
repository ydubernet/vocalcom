using System;

namespace OrdersManager.Application.Exceptions
{
    public class OrderNotFoundException : OrderException
    {
        public string OrderId { get; }

        public override string ErrorCode => "OrderNotFound";

        public OrderNotFoundException(string orderId)
            : base($"Order '{orderId}' not found.")
        {
            OrderId = orderId;
        }
    }
}
