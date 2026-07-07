namespace ContentOps.Contracts
{
    /// <summary>
    /// Событие успешного импорта контента.
    /// </summary>
    public class ContentImportedEvent : IIntegrationEvent
    {
        public Guid ContentId { get; }
        public string Title { get; }
        public string Content { get; }

        public ContentImportedEvent(Guid contentId, string title, string content)
        {
            ContentId = contentId;
            Title = title;
            Content = content;
        }
    }
}