namespace ContentOps.Notification
{
    /// <summary>
    /// Публичный интерфейс (API) сервиса уведомлений и логирования.
    /// </summary>
    public interface INotificationApi
    {
        /// <summary>
        /// Отправляет системное или пользовательское уведомление.
        /// </summary>
        /// <param name="message">Текст уведомления.</param>
        void SendNotification(string message);
    }
}