using ContentOps.Contracts;
using ContentOps.Notification.Abstractions;

namespace ContentOps.Notification.Services
{
    /// <summary>
    /// Реализация сервиса уведомлений, рассылающая сообщения по всем доступным каналам.
    /// </summary>
    public class NotificationService : INotificationApi
    {
        private readonly IEnumerable<INotificationChannel> _channels;

        public NotificationService(IEnumerable<INotificationChannel> channels)
        {
            _channels = channels;
        }

        public void SendNotification(string message)
        {
            this.LogInfo("Получен запрос на веерную рассылку уведомлений...");

            foreach (var channel in _channels)
            {
                channel.Send(message);
            }
        }
    }
}