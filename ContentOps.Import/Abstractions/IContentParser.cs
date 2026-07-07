using ContentOps.Import.Models;

namespace ContentOps.Import.Abstractions
{
    /// <summary>
    /// Интерфейс стратегии для парсинга различных форматов данных.
    /// </summary>
    internal interface IContentParser
    {
        /// <summary>
        /// Проверяет, может ли данная стратегия обработать указанный формат данных.
        /// </summary>
        bool CanParse(string format);

        /// <summary>
        /// Парсит сырую строку в объект статьи.
        /// </summary>
        Article Parse(string rawData);
    }
}