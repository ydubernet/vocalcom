using System;
using System.Collections.Generic;

namespace OrdersManager.Application.Exceptions
{
    public class OrderValidationException : OrderException
    {
        public IEnumerable<string> Errors { get; }

        public override string ErrorCode => "OrderValidationFailed";

        public OrderValidationException(IEnumerable<string> errors)
            : base("One or more validation errors occurred when processing the order.")
        {
            Errors = errors ?? Array.Empty<string>();
        }
    }
}
