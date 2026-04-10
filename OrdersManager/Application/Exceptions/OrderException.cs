using System;

namespace OrdersManager.Application.Exceptions
{
    public abstract class OrderException : Exception
    {
        public virtual string ErrorCode { get; }

        protected OrderException(string message, string? errorCode = null)
            : base(message)
        {
            ErrorCode = errorCode ?? GetType().Name;
        }
    }
}
