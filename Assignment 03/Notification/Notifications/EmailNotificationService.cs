using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Notifications;

public class EmailNotificationService : INotificationService
{
    public void SendNotification(string recipient, string message)
    {
        Console.WriteLine($"Sending Email Notification To :{recipient} ");
        Console.WriteLine($"Message : {message} ");
        Console.WriteLine($"Email Notification Sent");
    }
}
