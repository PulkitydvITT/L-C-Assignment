using System.Collections.Generic;

namespace OrderManagement
{
    public class OrderValidator
    {
        private static readonly HashSet<string> ValidPaymentMethods =
            new() { "Cash", "Card", "UPI" };

        public void Validate(Order order)
        {
            ValidateItems(order.Items);
            ValidateCustomer(order.Customer);
            ValidatePaymentMethod(order.PaymentMethod);
            ValidateOrderItems(order.Items);
        }

        private void ValidateItems(List<OrderItem> items)
        {
            if (items == null || items.Count == 0)
            {
                throw new OrderValidationException("Order items cannot be empty.");
            }
        }

        private void ValidateCustomer(Customer customer)
        {
            ValidateRequiredField(customer.Name, "Customer name");
            ValidateRequiredField(customer.Email, "Email");
            ValidateRequiredField(customer.Address, "Address");
        }

        private void ValidateRequiredField(string value, string fieldName)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new OrderValidationException($"{fieldName} is required.");
            }
        }

        private void ValidatePaymentMethod(string paymentMethod)
        {
            if (!ValidPaymentMethods.Contains(paymentMethod))
            {
                throw new OrderValidationException("Invalid payment method.");
            }
        }

        private void ValidateOrderItems(List<OrderItem> items)
        {
            foreach (var item in items)
            {
                ValidateProductDetails(item);
                ValidateStock(item);
            }
        }

        private void ValidateProductDetails(OrderItem item)
        {
            if (item.Quantity <= 0 || item.Price <= 0)
            {
                throw new OrderValidationException("Invalid product details.");
            }
        }

        private void ValidateStock(OrderItem item)
        {
            if (item.Quantity > item.AvailableStock)
            {
                throw new OrderValidationException($"Insufficient stock for {item.ProductName}");
            }
        }
    }
}
