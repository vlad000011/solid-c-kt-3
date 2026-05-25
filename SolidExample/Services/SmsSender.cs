using System;

namespace SolidExample.Services
{
    // SRP
    // Класс отвечает только за отправку SMS
    public class SmsSender : IMessageSender
    {
        public void Send(string message)
        {
            Console.WriteLine($"SMS отправлено: {message}");
        }
    }
}