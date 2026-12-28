namespace OrderManagement
{
    public class InventoryService
    {
        public void UpdateStock(OrderItem item)
        {
            item.AvailableStock -= item.Quantity;
        }
    }
}
