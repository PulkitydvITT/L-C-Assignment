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
}
