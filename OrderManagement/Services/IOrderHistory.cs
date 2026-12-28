using System.Collections.Generic;

namespace OrderManagement
{
    public interface IOrderHistory
    {
        void Save(string orderId, Order order, OrderAmount amount);
        IReadOnlyList<string> GetHistory();
    }
}
