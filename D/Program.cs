using System;

namespace DIP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Choose the notification method

            // Use Email
            INotification email = new EmailNotification();

            // Or use SMS
            // INotification sms = new SMSNotification();

            // Inject dependency into service
            NotificationService service = new NotificationService(email);

            // Use service
            service.AlertUser("Your invoice has been generated.");
        }
    }
}

