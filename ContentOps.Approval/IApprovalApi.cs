namespace ContentOps.Approval
{
    /// <summary>
    /// Публичный интерфейс (API) сервиса рецензирования и модерации контента.
    /// </summary>
    public interface IApprovalApi
    {
        /// <summary>
        /// Запускает процесс проверки и модерации статьи, поступившей из внешних источников.
        /// </summary>
        /// <param name="contentId">Уникальный идентификатор статьи.</param>
        /// <param name="title">Заголовок статьи.</param>
        /// <param name="content">Текстовое содержимое статьи.</param>
        void ProcessImportedContent(Guid contentId, string title, string content);
    }
}