using ContentOps.Contracts;

namespace ContentOps.Core
{
    /// <summary>
    /// Реализация шины событий в оперативной памяти (In-Memory).
    /// </summary>
    public class InMemoryEventBus : IEventBus
    {
        // Словарь, где ключ — тип события, а значение — список экшенов-подписчиков
        private readonly Dictionary<Type, List<object>> _handlers = new Dictionary<Type, List<object>>();

        public void Publish<TEvent>(TEvent integrationEvent) where TEvent : IIntegrationEvent
        {
            var eventType = typeof(TEvent);

            if (_handlers.ContainsKey(eventType))
            {
                foreach (var handler in _handlers[eventType])
                {
                    var action = (Action<TEvent>)handler;
                    action.Invoke(integrationEvent);
                }
            }
        }

        public void Subscribe<TEvent>(Action<TEvent> handler) where TEvent : IIntegrationEvent
        {
            var eventType = typeof(TEvent);

            if (!_handlers.ContainsKey(eventType))
            {
                _handlers[eventType] = new List<object>();
            }

            _handlers[eventType].Add(handler);
        }
    }
}