using System; 

using System.Collections.Generic; 

using System.IO; 

 

namespace OrderManagement 

{ 

    public class OrderItem 

    { 

        public string ProductName { get; set; } 

        public decimal Price { get; set; } 

        public int Quantity { get; set; } 

        public int AvailableStock { get; set; } 

    } 

 

    public class OrderProcessor 

    { 

        private decimal _totalAmount; 

        private readonly List<string> _orderHistory = new(); 

 

        public decimal ProcessOrder( 

            List<OrderItem> items, 

            string customerName, 

            string email, 

            string address, 

            string paymentMethod, 

            string discountCode, 

            bool sendEmail, 

            bool updateInventory) 

        { 

            Console.WriteLine("================================"); 

            Console.WriteLine("       ORDER PROCESSING"); 

            Console.WriteLine("================================"); 

 

            if (items == null || items.Count == 0) 

            { 

                Console.WriteLine("Order items cannot be empty."); 

                return 0; 

            } 

 

            if (string.IsNullOrEmpty(customerName)) 

            { 

                Console.WriteLine("Customer name is required."); 

                return 0; 

            } 

 

            if (string.IsNullOrEmpty(email)) 

            { 

                Console.WriteLine("Email is required."); 

                return 0; 

            } 

 

            if (string.IsNullOrEmpty(address)) 

            { 

                Console.WriteLine("Address is required."); 

                return 0; 

            } 

 

            if (paymentMethod != "Cash" && 

                paymentMethod != "Card" && 

                paymentMethod != "UPI") 

            { 

                Console.WriteLine("Invalid payment method."); 

                return 0; 

            } 

 

            decimal subtotal = 0; 

 

            foreach (var item in items) 

            { 

                if (item.Quantity <= 0 || item.Price <= 0) 

                { 

                    Console.WriteLine("Invalid product details."); 

                    return 0; 

                } 

 

                if (item.Quantity > item.AvailableStock) 

                { 

                    Console.WriteLine( 

                        $"Insufficient stock for {item.ProductName}"); 

                    return 0; 

                } 

 

                subtotal += item.Price * item.Quantity; 

            } 

 

            decimal discount = 0; 

 

            if (discountCode == "SAVE10") 

            { 

                discount = subtotal * 0.10m; 

            } 

            else if (discountCode == "SAVE20") 

            { 

                discount = subtotal * 0.20m; 

            } 

            else if (discountCode == "WELCOME") 

            { 

                discount = subtotal * 0.05m; 

            } 

 

            _totalAmount = subtotal - discount; 

 

            if (_totalAmount > 5000) 

            { 

                _totalAmount += 0; // Placeholder for additional charges 

            } 

 

            if (paymentMethod == "Cash") 

            { 

                Console.WriteLine("Cash payment selected."); 

            } 

            else if (paymentMethod == "Card") 

            { 

                Console.WriteLine("Card payment selected."); 

            } 

            else if (paymentMethod == "UPI") 

            { 

                Console.WriteLine("UPI payment selected."); 

            } 

 

            string orderId = Guid.NewGuid().ToString(); 

 

            Console.WriteLine("--------------------------------"); 

            Console.WriteLine("Customer: " + customerName); 

            Console.WriteLine("Email: " + email); 

            Console.WriteLine("Address: " + address); 

            Console.WriteLine("Payment: " + paymentMethod); 

            Console.WriteLine("--------------------------------"); 

 

            foreach (var item in items) 

            { 

                Console.WriteLine( 

                    item.ProductName + " | " + 

                    item.Quantity + " | " + 

                    item.Price + " | " + 

                    (item.Price * item.Quantity)); 

 

                if (updateInventory) 

                { 

                    item.AvailableStock = 

                        item.AvailableStock - item.Quantity; 

                } 

            } 

 

            Console.WriteLine("--------------------------------"); 

            Console.WriteLine("Subtotal: " + subtotal); 

            Console.WriteLine("Discount: " + discount); 

            Console.WriteLine("Final Amount: " + _totalAmount); 

            Console.WriteLine("Order ID: " + orderId); 

 

            _orderHistory.Add( 

                orderId + " - " + customerName + " - " + _totalAmount); 

 

            File.AppendAllText( 

                "order-history.txt", 

                orderId + "," + customerName + "," + 

                email + "," + _totalAmount + Environment.NewLine); 

 

            if (sendEmail) 

            { 

                Console.WriteLine( 

                    "Sending confirmation email to " + email); 

 

                // Simulating email sending 

                Console.WriteLine("Email sent successfully."); 

            } 

 

            Console.WriteLine("Order processed successfully."); 

            Console.WriteLine("================================"); 

 

            return _totalAmount; 

        } 

 

        public void ShowOrderHistory() 

        { 

            Console.WriteLine("ORDER HISTORY"); 

 

            foreach (var order in _orderHistory) 

            { 

                Console.WriteLine(order); 

            } 

        } 

    } 

 

    internal class Program 

    { 

        static void Main(string[] args) 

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

 

            var processor = new OrderProcessor(); 

 

            decimal total = processor.ProcessOrder( 

                items, 

                "Rahul", 

                "rahul@example.com", 

                "Patna, Bihar", 

                "UPI", 

                "SAVE10", 

                true, 

                true); 

 

            Console.WriteLine("Returned Total: " + total); 

 

            processor.ShowOrderHistory(); 

 

            Console.ReadLine(); 

        } 

    } 

}
