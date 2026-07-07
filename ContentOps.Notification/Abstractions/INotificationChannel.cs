namespace ContentOps.Notification.Abstractions
{
    /// <summary>
    /// Интерфейс для различных каналов отправки уведомлений.
    /// </summary>
    public interface INotificationChannel
    {
        /// <summary>
        /// Имя канала для логирования (например, Email, Telegram).
        /// </summary>
        string ChannelName { get; }

        /// <summary>
        /// Отправляет сообщение через текущий канал.
        /// </summary>
        void Send(string message);
    }
}