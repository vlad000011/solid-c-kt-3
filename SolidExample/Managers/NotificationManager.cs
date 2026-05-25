using SolidExample.Models;
using SolidExample.Services;

namespace SolidExample.Managers
{
    // OCP + DIP
    // Класс не зависит от конкретной реализации Email/SMS
    // Можно добавить новый способ отправки без изменения класса
    public class NotificationManager
    {
        private readonly IMessageSender _messageSender;

        // DIP
        // Зависимость передается через конструктор
        public NotificationManager(IMessageSender messageSender)
        {
            _messageSender = messageSender;
        }

        public void Notify(User user)
        {
            _messageSender.Send($"Привет, {user.Name}!");
        }
    }
}