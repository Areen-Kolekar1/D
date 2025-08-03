using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIP
{
    // High-level class depends on INotification, not on Email or SMS directly
    public class NotificationService
    {
        private readonly INotification _notification;

        // Constructor injection: we pass the dependency (Email/SMS)
        public NotificationService(INotification notification)
        {
            _notification = notification;
        }

        // High-level method
        public void AlertUser(string message)
        {
            _notification.Send(message);
        }
    }
}

