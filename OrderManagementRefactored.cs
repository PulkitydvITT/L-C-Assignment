using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace OrderManagement
{
    public class OrderItem
    {
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int AvailableStock { get; set; }

        public decimal CalculateTotal()
        {
            return Price * Quantity;
        }
    }

    public class Customer
    {
        public string Name { get; }
        public string Email { get; }
        public string Address { get; }

        public Customer(string name, string email, string address)
        {
            Name = name;
            Email = email;
            Address = address;
        }
    }

    public class Order
    {
        public string Id { get; }
        public List<OrderItem> Items { get; }
        public Customer Customer { get; }
        public string PaymentMethod { get; }
        public string DiscountCode { get; }

        public Order(
            List<OrderItem> items,
            Customer customer,
            string paymentMethod,
            string discountCode)
        {
            Id = Guid.NewGuid().ToString();
            Items = items;
            Customer = customer;
            PaymentMethod = paymentMethod;
            DiscountCode = discountCode;
        }
    }

    public class OrderAmount
    {
        public decimal Subtotal { get; }
        public decimal Discount { get; }
        public decimal Total => Subtotal - Discount;

        public OrderAmount(decimal subtotal, decimal discount)
        {
            Subtotal = subtotal;
            Discount = discount;
        }
    }

    public class OrderValidationException : Exception
    {
        public OrderValidationException(string message)
            : base(message)
        {
        }
    }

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
                throw new OrderValidationException(
                    "Order items cannot be empty.");
            }
        }

        private void ValidateCustomer(Customer customer)
        {
            if (customer == null)
            {
                throw new OrderValidationException(
                    "Customer details are required.");
            }

            ValidateRequiredField(customer.Name, "Customer name");
            ValidateRequiredField(customer.Email, "Email");
            ValidateRequiredField(customer.Address, "Address");
        }

        private void ValidateRequiredField(
            string value, string fieldName)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new OrderValidationException(
                    $"{fieldName} is required.");
            }
        }

        private void ValidatePaymentMethod(string paymentMethod)
        {
            if (!ValidPaymentMethods.Contains(paymentMethod))
            {
                throw new OrderValidationException(
                    "Invalid payment method.");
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
            if (item == null ||
                item.Quantity <= 0 ||
                item.Price <= 0)
            {
                throw new OrderValidationException(
                    "Invalid product details.");
            }
        }

        private void ValidateStock(OrderItem item)
        {
            if (item.Quantity > item.AvailableStock)
            {
                throw new OrderValidationException(
                    $"Insufficient stock for {item.ProductName}");
            }
        }
    }

    public class OrderCalculator
    {
        private const decimal Save10Rate = 0.10m;
        private const decimal Save20Rate = 0.20m;
        private const decimal WelcomeRate = 0.05m;

        public OrderAmount Calculate(Order order)
        {
            decimal subtotal = CalculateSubtotal(order.Items);

            decimal discount = CalculateDiscount(
                subtotal, order.DiscountCode);

            return new OrderAmount(subtotal, discount);
        }

        private decimal CalculateSubtotal(List<OrderItem> items)
        {
            return items.Sum(item => item.CalculateTotal());
        }

        private decimal CalculateDiscount(
            decimal subtotal, string discountCode)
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

    public class InventoryService
    {
        public void UpdateStock(Order order)
        {
            foreach (var item in order.Items)
            {
                item.AvailableStock -= item.Quantity;
            }
        }
    }

    public class EmailService
    {
        public void SendConfirmation(Customer customer)
        {
            Console.WriteLine(
                $"Sending confirmation email to {customer.Email}");

            Console.WriteLine("Email sent successfully.");
        }
    }

    public interface IOrderHistory
    {
        void Save(Order order, OrderAmount amount);

        IReadOnlyList<string> GetHistory();
    }

    public class FileOrderHistory : IOrderHistory
    {
        private const string HistoryFilePath = "order-history.txt";

        private readonly List<string> _orderHistory = new();

        public void Save(Order order, OrderAmount amount)
        {
            AppendToFile(order, amount);
            AddToHistory(order, amount);
        }

        private void AppendToFile(Order order, OrderAmount amount)
        {
            string record =
                $"{order.Id},{order.Customer.Name}," +
                $"{order.Customer.Email},{amount.Total}";

            File.AppendAllText(
                HistoryFilePath,
                record + Environment.NewLine);
        }

        private void AddToHistory(Order order, OrderAmount amount)
        {
            string record =
                $"{order.Id} - {order.Customer.Name} - {amount.Total}";

            _orderHistory.Add(record);
        }

        public IReadOnlyList<string> GetHistory()
        {
            return _orderHistory.AsReadOnly();
        }
    }

    public class OrderPrinter
    {
        private const string Border =
            "================================";

        private const string Separator =
            "--------------------------------";

        public void PrintHeader()
        {
            Console.WriteLine(Border);
            Console.WriteLine("       ORDER PROCESSING");
            Console.WriteLine(Border);
        }

        public void PrintReceipt(Order order, OrderAmount amount)
        {
            PrintPaymentMethod(order.PaymentMethod);
            PrintCustomerDetails(order.Customer, order.PaymentMethod);
            PrintItems(order.Items);
            PrintAmount(order.Id, amount);
        }

        private void PrintPaymentMethod(string paymentMethod)
        {
            Console.WriteLine(
                $"{paymentMethod} payment selected.");
        }

        private void PrintCustomerDetails(
            Customer customer, string paymentMethod)
        {
            Console.WriteLine(Separator);
            Console.WriteLine($"Customer: {customer.Name}");
            Console.WriteLine($"Email: {customer.Email}");
            Console.WriteLine($"Address: {customer.Address}");
            Console.WriteLine($"Payment: {paymentMethod}");
            Console.WriteLine(Separator);
        }

        private void PrintItems(List<OrderItem> items)
        {
            foreach (var item in items)
            {
                Console.WriteLine(
                    $"{item.ProductName} | " +
                    $"{item.Quantity} | " +
                    $"{item.Price} | " +
                    $"{item.CalculateTotal()}");
            }
        }

        private void PrintAmount(string orderId, OrderAmount amount)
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

        public void PrintHistory(IReadOnlyList<string> history)
        {
            Console.WriteLine("ORDER HISTORY");

            foreach (var record in history)
            {
                Console.WriteLine(record);
            }
        }
    }

    public class OrderProcessor
    {
        private readonly OrderValidator _validator;
        private readonly OrderCalculator _calculator;
        private readonly IOrderHistory _orderHistory;
        private readonly OrderPrinter _printer;

        public OrderProcessor(
            OrderValidator validator,
            OrderCalculator calculator,
            IOrderHistory orderHistory,
            OrderPrinter printer)
        {
            _validator = validator;
            _calculator = calculator;
            _orderHistory = orderHistory;
            _printer = printer;
        }

        public OrderAmount PrepareOrder(Order order)
        {
            _validator.Validate(order);

            return _calculator.Calculate(order);
        }

        public void ProcessOrder(Order order, OrderAmount amount)
        {
            _printer.PrintReceipt(order, amount);
            _orderHistory.Save(order, amount);
        }

        public void ShowOrderHistory()
        {
            _printer.PrintHistory(_orderHistory.GetHistory());
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            var order = CreateOrder();

            var printer = new OrderPrinter();
            var inventoryService = new InventoryService();
            var emailService = new EmailService();

            IOrderHistory orderHistory = new FileOrderHistory();

            var processor = new OrderProcessor(
                new OrderValidator(),
                new OrderCalculator(),
                orderHistory,
                printer);

            try
            {
                printer.PrintHeader();

                OrderAmount amount = processor.PrepareOrder(order);

                processor.ProcessOrder(order, amount);

                inventoryService.UpdateStock(order);

                emailService.SendConfirmation(order.Customer);

                printer.PrintSuccess();

                Console.WriteLine($"Returned Total: {amount.Total}");
            }
            catch (OrderValidationException exception)
            {
                Console.WriteLine(exception.Message);
                Console.WriteLine("Returned Total: 0");
            }
            catch (IOException exception)
            {
                Console.WriteLine(
                    $"Unable to save order history: {exception.Message}");
            }
            catch (UnauthorizedAccessException exception)
            {
                Console.WriteLine(
                    $"Unable to access order history: {exception.Message}");
            }

            processor.ShowOrderHistory();

            Console.ReadLine();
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

            var customer = new Customer(
                "Rahul",
                "rahul@example.com",
                "Patna, Bihar");

            return new Order(
                items,
                customer,
                "UPI",
                "SAVE10");
        }
    }
}
