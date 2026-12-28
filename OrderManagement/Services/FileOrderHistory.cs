using System;
using System.Collections.Generic;
using System.IO;

namespace OrderManagement
{
    public class FileOrderHistory : IOrderHistory
    {
        private const string HistoryFilePath = "order-history.txt";
        private readonly List<string> _orderHistory = new();

        public void Save(string orderId, Order order, OrderAmount amount)
        {
            AddToHistory(orderId, order, amount);
            AppendToFile(orderId, order, amount);
        }

        private void AddToHistory(string orderId, Order order, OrderAmount amount)
        {
            string record = $"{orderId} - {order.Customer.Name} - {amount.Total}";
            _orderHistory.Add(record);
        }

        private void AppendToFile(string orderId, Order order, OrderAmount amount)
        {
            string record = $"{orderId},{order.Customer.Name}," +
                $"{order.Customer.Email},{amount.Total}";
            File.AppendAllText(HistoryFilePath, record + Environment.NewLine);
        }

        public IReadOnlyList<string> GetHistory()
        {
            return _orderHistory.AsReadOnly();
        }
    }
}
