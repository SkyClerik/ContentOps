namespace ContentOps.Import.Models
{
    /// <summary>
    /// Модель импортированной статьи внутри системы.
    /// </summary>
    public class Article
    {
        /// <summary>
        /// Уникальный идентификатор статьи.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Заголовок статьи.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Основное текстовое содержимое статьи.
        /// </summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// Автор материала.
        /// </summary>
        public string Author { get; set; } = string.Empty;
    }
}