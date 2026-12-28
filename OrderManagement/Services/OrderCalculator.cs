using System.Collections.Generic;
using System.Linq;

namespace OrderManagement
{
    public class OrderCalculator
    {
        private const decimal Save10Rate = 0.10m;
        private const decimal Save20Rate = 0.20m;
        private const decimal WelcomeRate = 0.05m;

        public OrderAmount Calculate(Order order)
        {
            decimal subtotal = CalculateSubtotal(order.Items);
            decimal discount = CalculateDiscount(subtotal, order.DiscountCode);
            return new OrderAmount(subtotal, discount);
        }

        private decimal CalculateSubtotal(List<OrderItem> items)
        {
            return items.Sum(item => item.CalculateTotal());
        }

        private decimal CalculateDiscount(decimal subtotal, string discountCode)
        {
            return subtotal * GetDiscountRate(discountCode);
        }

        private decimal GetDiscountRate(string discountCode)
        {
            return discountCode switch
            {
                "SAVE10" => Save10Rate,
                "SAVE20" => Save20Rate,
                "WELCOME" => WelcomeRate,
                _ => 0m
            };
        }
    }
}
