using System;

namespace OrderManagement
{
    public class OrderProcessor
    {
        private readonly OrderValidator _validator;
        private readonly OrderCalculator _calculator;
        private readonly InventoryService _inventory;
        private readonly EmailService _emailService;
        private readonly IOrderHistory _orderHistory;
        private readonly OrderPrinter _printer;

        public OrderProcessor(OrderValidator validator, OrderCalculator calculator,
            InventoryService inventory, EmailService emailService,
            IOrderHistory orderHistory, OrderPrinter printer)
        {
            _validator = validator;
            _calculator = calculator;
            _inventory = inventory;
            _emailService = emailService;
            _orderHistory = orderHistory;
            _printer = printer;
        }

        public decimal ProcessOrder(Order order, bool sendEmail, bool updateInventory)
        {
            _printer.PrintHeader();

            try
            {
                _validator.Validate(order);
                OrderAmount amount = _calculator.Calculate(order);
                _printer.PrintPaymentMethod(order.PaymentMethod);
                string orderId = Guid.NewGuid().ToString();
                _printer.PrintCustomerDetails(order.Customer, order.PaymentMethod);
                ProcessOrderItems(order, updateInventory);
                _printer.PrintAmount(orderId, amount);
                _orderHistory.Save(orderId, order, amount);

                if (sendEmail)
                {
                    _emailService.SendConfirmation(order.Customer);
                }

                _printer.PrintSuccess();
                return amount.Total;
            }
            catch (OrderValidationException exception)
            {
                _printer.PrintError(exception.Message);
                return 0;
            }
        }

        private void ProcessOrderItems(Order order, bool updateInventory)
        {
            foreach (var item in order.Items)
            {
                _printer.PrintItem(item);
                if (updateInventory)
                {
                    _inventory.UpdateStock(item);
                }
            }
        }

        public void ShowOrderHistory()
        {
            _printer.PrintHistory(_orderHistory.GetHistory());
        }
    }
}
