using System;
using System.Collections.Generic;

namespace OrderManagement
{
    public class OrderPrinter
    {
        private const string Border = "================================";
        private const string Separator = "--------------------------------";

        public void PrintHeader()
        {
            Console.WriteLine(Border);
            Console.WriteLine("       ORDER PROCESSING");
            Console.WriteLine(Border);
        }

        public void PrintPaymentMethod(string paymentMethod)
        {
            Console.WriteLine($"{paymentMethod} payment selected.");
        }

        public void PrintCustomerDetails(Customer customer, string paymentMethod)
        {
            Console.WriteLine(Separator);
            Console.WriteLine($"Customer: {customer.Name}");
            Console.WriteLine($"Email: {customer.Email}");
            Console.WriteLine($"Address: {customer.Address}");
            Console.WriteLine($"Payment: {paymentMethod}");
            Console.WriteLine(Separator);
        }

        public void PrintItem(OrderItem item)
        {
            Console.WriteLine($"{item.ProductName} | {item.Quantity} | " +
                $"{item.Price} | {item.CalculateTotal()}");
        }

        public void PrintAmount(string orderId, OrderAmount amount)
        {
            Console.WriteLine(Separator);
            Console.WriteLine($"Subtotal: {amount.Subtotal}");
            Console.WriteLine($"Discount: {amount.Discount}");
            Console.WriteLine($"Final Amount: {amount.Total}");
            Console.WriteLine($"Order ID: {orderId}");
        }

        public void PrintSuccess()
        {
            Console.WriteLine("Order processed successfully.");
            Console.WriteLine(Border);
        }

        public void PrintError(string message)
        {
            Console.WriteLine(message);
        }

        public void PrintHistory(IReadOnlyList<string> history)
        {
            Console.WriteLine("ORDER HISTORY");
            foreach (var record in history)
            {
                Console.WriteLine(record);
            }
        }
    }
}
