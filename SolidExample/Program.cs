using SolidExample.Managers;
using SolidExample.Models;
using SolidExample.Services;

namespace SolidExample
{
    class Program
    {
        static void Main(string[] args)
        {
            User user = new User("Алексей");

            // Используем Email
            IMessageSender emailSender = new EmailSender();
            NotificationManager emailManager = new NotificationManager(emailSender);
            emailManager.Notify(user);

            // Используем SMS
            IMessageSender smsSender = new SmsSender();
            NotificationManager smsManager = new NotificationManager(smsSender);
            smsManager.Notify(user);
        }
    }
}