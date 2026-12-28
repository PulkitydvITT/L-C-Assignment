using System;
using System.Collections.Generic;

namespace OrderManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Order order = CreateOrder();
            OrderProcessor processor = CreateOrderProcessor();
            decimal total = processor.ProcessOrder(order,
                sendEmail: true, updateInventory: true);
            Console.WriteLine($"Returned Total: {total}");
            processor.ShowOrderHistory();
            Console.ReadLine();
        }

        private static OrderProcessor CreateOrderProcessor()
        {
            return new OrderProcessor(
                new OrderValidator(),
                new OrderCalculator(),
                new InventoryService(),
                new EmailService(),
                new FileOrderHistory(),
                new OrderPrinter());
        }

        private static Order CreateOrder()
        {
            var items = new List<OrderItem>
            {
                new OrderItem
                {
                    ProductName = "Laptop",
                    Price = 50000,
                    Quantity = 1,
                    AvailableStock = 5
                },
                new OrderItem
                {
                    ProductName = "Mouse",
                    Price = 1000,
                    Quantity = 2,
                    AvailableStock = 10
                }
            };

            var customer = new Customer("Rahul", "rahul@example.com", "Patna, Bihar");
            return new Order(items, customer, "UPI", "SAVE10");
        }
    }
}
