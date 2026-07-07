using ContentOps.Contracts;
using ContentOps.Notification.Abstractions;

namespace ContentOps.Notification.Channels
{
    /// <summary>
    /// Канал отправки уведомлений через Email.
    /// </summary>
    public class EmailNotificationChannel : INotificationChannel
    {
        public string ChannelName => "Email-шлюз";

        public void Send(string message)
        {
            this.LogInfo($"[NotificationService] [EMAIL] Отправлено письмо на admin@contentops.com: {message}");
        }
    }
}