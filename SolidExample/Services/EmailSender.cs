using System;

namespace SolidExample.Services
{
    // SRP
    // Класс отвечает только за отправку Email
    public class EmailSender : IMessageSender
    {
        public void Send(string message)
        {
            Console.WriteLine($"Email отправлен: {message}");
        }
    }
}