using ContentOps.Approval.Abstractions;
using ContentOps.Approval.Models;
using ContentOps.Contracts;

namespace ContentOps.Approval.States
{
    /// <summary>
    /// Конечный статус "Одобрено". Никакие действия больше недоступны.
    /// </summary>
    public class ApprovedState : IArticleState
    {
        public void HandleReview(ApprovalArticle article)
        {
            this.LogInfo($"[ApprovalService] Ошибка: Одобренную статью нельзя вернуть на проверку.");
        }

        public void HandleApprove(ApprovalArticle article)
        {
            this.LogInfo($"[ApprovalService] Статья уже была одобрена ранее.");
        }
    }
}