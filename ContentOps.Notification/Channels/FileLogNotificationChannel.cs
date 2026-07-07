using ContentOps.Contracts;
using ContentOps.Notification.Abstractions;

namespace ContentOps.Notification.Channels
{
    /// <summary>
    /// Канал уведомлений, записывающий события в системный лог.
    /// </summary>
    public class FileLogNotificationChannel : INotificationChannel
    {
        public string ChannelName => "Лог-файл";

        public void Send(string message)
        {
            this.LogInfo($"[NotificationService] [FILE LOG] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] СИСТЕМНЫЙ СЛЕД: {message}");
        }
    }
}