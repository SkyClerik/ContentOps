using ContentOps.Approval.Abstractions;
using ContentOps.Approval.Models;
using ContentOps.Contracts;

namespace ContentOps.Approval.States
{
    /// <summary>
    /// Состояние "На проверке". Статью теперь можно одобрить.
    /// </summary>
    public class ReviewState : IArticleState
    {
        public void HandleReview(ApprovalArticle article)
        {
            this.LogInfo($"[ApprovalService] Статья '{article.Title}' уже находится на проверке.");
        }

        public void HandleApprove(ApprovalArticle article)
        {
            this.LogInfo($"[ApprovalService] Модерация успешна. Статья '{article.Title}' одобрена к публикации.");

            article.TransitionTo(new ApprovedState());
        }
    }
}