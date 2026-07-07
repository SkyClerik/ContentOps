using Newtonsoft.Json;
using ContentOps.Import.Abstractions;
using ContentOps.Import.Models;

namespace ContentOps.Import.Strategies
{
    /// <summary>
    /// Стратегия парсинга данных из формата JSON.
    /// </summary>
    internal class JsonContentParser : IContentParser
    {
        public bool CanParse(string format)
        {
            return format.Trim().StartsWith("{");
        }

        public Article Parse(string rawData)
        {
            try
            {
                var data = JsonConvert.DeserializeAnonymousType(rawData, new { title = "", content = "", author = "" });

                if (data == null)
                {
                    throw new InvalidOperationException("Не удалось десериализовать JSON: результат пуст.");
                }

                return new Article
                {
                    Id = Guid.NewGuid(),
                    Title = data.title ?? "Без названия",
                    Content = data.content ?? string.Empty,
                    Author = data.author ?? "Аноним"
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ошибка парсинга JSON формата.", ex);
            }
        }
    }
}