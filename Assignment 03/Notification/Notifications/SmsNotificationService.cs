using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Notifications;

public class SmsNotificationService : INotificationService
{
    public void SendNotification(string recipient, string message)
    {
        Console.WriteLine($"Sending SMS Notification To :{recipient} ");
        Console.WriteLine($"Message : {message} ");
        Console.WriteLine($"SMS Notification Sent");
    }
}
