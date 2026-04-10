using System;

namespace OrdersManager.Application.Exceptions
{
    public class OrderRetrievalException : OrderException
    {
        public override string ErrorCode => "OrderRetrievalFailed";

        public OrderRetrievalException(string message)
            : base(message)
        {
        }
    }
}
