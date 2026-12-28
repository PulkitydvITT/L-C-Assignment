namespace OrderManagement
{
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
}
