using ContentOps.Approval.Abstractions;
using ContentOps.Approval.Models;
using ContentOps.Contracts;

namespace ContentOps.Approval.States
{
    /// <summary>
    /// Состояние "Черновик". Статью можно отправить на проверку, но нельзя сразу одобрить.
    /// </summary>
    public class DraftState : IArticleState
    {
        public void HandleReview(ApprovalArticle article)
        {
            this.LogInfo($"[ApprovalService] Статья '{article.Title}' отправлена на модерацию.");

            article.TransitionTo(new ReviewState());
        }

        public void HandleApprove(ApprovalArticle article)
        {
            this.LogInfo($"[ApprovalService] Ошибка: Черновик нельзя одобрить без проверки!");
        }
    }
}