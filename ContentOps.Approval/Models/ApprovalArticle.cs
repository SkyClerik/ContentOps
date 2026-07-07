using ContentOps.Approval.Abstractions;

namespace ContentOps.Approval.Models
{
    /// <summary>
    /// Модель статьи в контексте процесса модерации и рецензирования.
    /// </summary>
    public class ApprovalArticle
    {
        private IArticleState _currentState;

        public Guid Id { get; }
        public string Title { get; }
        public string Content { get; }

        public ApprovalArticle(Guid id, string title, string content)
        {
            Id = id;
            Title = title;
            Content = content;

            _currentState = new ContentOps.Approval.States.DraftState();
        }

        /// <summary>
        /// Позволяет объектам состояний переключать статус статьи.
        /// </summary>
        public void TransitionTo(IArticleState state)
        {
            _currentState = state;
        }

        /// <summary>
        /// Отправляет статью на проверку.
        /// </summary>
        public void SendToReview()
        {
            _currentState.HandleReview(this);
        }

        /// <summary>
        /// Утверждает и одобряет статью.
        /// </summary>
        public void Approve()
        {
            _currentState.HandleApprove(this);
        }
    }
}