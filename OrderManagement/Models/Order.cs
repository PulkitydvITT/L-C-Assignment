using System.Collections.Generic;

namespace OrderManagement
{
    public class Order
    {
        public List<OrderItem> Items { get; }
        public Customer Customer { get; }
        public string PaymentMethod { get; }
        public string DiscountCode { get; }

        public Order(List<OrderItem> items, Customer customer,
            string paymentMethod, string discountCode)
        {
            Items = items;
            Customer = customer;
            PaymentMethod = paymentMethod;
            DiscountCode = discountCode;
        }
    }
}
