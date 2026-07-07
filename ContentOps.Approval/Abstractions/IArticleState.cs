using ContentOps.Approval.Models;

namespace ContentOps.Approval.Abstractions
{
    /// <summary>
    /// Интерфейс для реализации состояний жизненного цикла статьи.
    /// </summary>
    public interface IArticleState
    {
        /// <summary>
        /// Логика перевода статьи на проверку для текущего состояния.
        /// </summary>
        void HandleReview(ApprovalArticle article);

        /// <summary>
        /// Логика одобрения статьи для текущего состояния.
        /// </summary>
        void HandleApprove(ApprovalArticle article);
    }
}