using System;

namespace OrderManagement
{
    public class EmailService
    {
        public void SendConfirmation(Customer customer)
        {
            Console.WriteLine($"Sending confirmation email to {customer.Email}");
            Console.WriteLine("Email sent successfully.");
        }
    }
}
