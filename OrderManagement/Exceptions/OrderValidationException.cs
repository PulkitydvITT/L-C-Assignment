using System;

namespace OrderManagement
{
    public class OrderValidationException : Exception
    {
        public OrderValidationException(string message) : base(message)
        {
        }
    }
}
