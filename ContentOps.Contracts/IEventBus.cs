namespace ContentOps.Contracts
{
    /// <summary>
    /// Интерфейс шины событий для организации слабой связанности между сервисами.
    /// </summary>
    public interface IEventBus
    {
        /// <summary>
        /// Публикует событие в шину для всех подписчиков.
        /// </summary>
        /// <typeparam name="TEvent">Тип публикуемого события.</typeparam>
        /// <param name="integrationEvent">Объект события с данными.</param>
        void Publish<TEvent>(TEvent integrationEvent) where TEvent : IIntegrationEvent;

        /// <summary>
        /// Подписывает обработчик на определенный тип события.
        /// </summary>
        /// <typeparam name="TEvent">Тип события, на которое оформляется подписка.</typeparam>
        /// <param name="handler">Делегат-обработчик, который выполнится при наступлении события.</param>
        void Subscribe<TEvent>(Action<TEvent> handler) where TEvent : IIntegrationEvent;
    }
}