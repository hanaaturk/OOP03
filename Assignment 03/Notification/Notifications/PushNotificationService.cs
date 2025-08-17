using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Notifications;

public class PushNotificationService : INotificationService
{
    public void SendNotification(string recipient, string message)
    {
        Console.WriteLine($"Sending Push Notification To :{recipient} ");
        Console.WriteLine($"Message : {message} ");
        Console.WriteLine($"Push Notification Sent");
    }
}
