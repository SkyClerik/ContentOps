namespace ContentOps.Contracts
{
    /// <summary>
    /// Событие, возникающее, когда контент успешно прошел модерацию и одобрен.
    /// </summary>
    public class ContentApprovedEvent : IIntegrationEvent
    {
        public Guid ContentId { get; }
        public string Title { get; }

        public ContentApprovedEvent(Guid contentId, string title)
        {
            ContentId = contentId;
            Title = title;
        }
    }
}