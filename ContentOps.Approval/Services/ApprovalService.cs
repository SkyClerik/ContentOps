using ContentOps.Approval.Models;
using ContentOps.Contracts;

namespace ContentOps.Approval.Services
{
    /// <summary>
    /// Сервис рецензирования и модерации текстового контента.
    /// Управляет жизненным циклом статей через внутреннюю стейт-машину.
    /// </summary>
    public class ApprovalService : IApprovalApi
    {
        private readonly IEventBus _eventBus;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="ApprovalService"/>.
        /// </summary>
        /// <param name="eventBus">Шина интеграционных событий для публикации результатов модерации.</param>
        public ApprovalService(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }

        /// <summary>
        /// Выполняет автоматический перехват и модерацию статьи, поступившей из шины событий.
        /// </summary>
        /// <param name="contentId">Уникальный идентификатор импортированной статьи.</param>
        /// <param name="title">Заголовок импортированной статьи.</param>
        /// <param name="content">Текстовое содержимое статьи.</param>
        public void ProcessImportedContent(Guid contentId, string title, string content)
        {
            this.LogInfo($"Автоматический перехват статьи из шины событий. Запуск стейт-машины для: {title}");

            var article = new ApprovalArticle(contentId, title, content);

            article.SendToReview();
            article.Approve();

            _eventBus.Publish(new ContentApprovedEvent(article.Id, article.Title));
        }
    }
}