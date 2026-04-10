using System;

namespace OrdersManager.Application.Exceptions
{
    public class OrderCreationException : OrderException
    {
        public override string ErrorCode => "OrderCreationFailed";

        public OrderCreationException(string message)
            : base(message)
        {
        }

        public OrderCreationException(string message, Exception inner)
            : base(message)
        {
        }
    }
}
