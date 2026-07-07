namespace ContentOps.Import
{
    /// <summary>
    /// Публичный интерфейс (API) сервиса импорта и парсинга данных.
    /// Предоставляет методы для первичной обработки входящего контента.
    /// </summary>
    public interface IImportApi
    {
        /// <summary>
        /// Выполняет импорт и валидацию сырых текстовых данных.
        /// </summary>
        /// <param name="rawData">Строка данных в поддерживаемом формате (JSON/Markdown).</param>
        /// <returns>Флаг успешности обработки.</returns>
        bool ImportRawContent(string rawData);
    }
}