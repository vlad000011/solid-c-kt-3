namespace SolidExample.Services
{
    // ISP + DIP
    // Интерфейс содержит только нужный метод
    public interface IMessageSender
    {
        void Send(string message);
    }
}