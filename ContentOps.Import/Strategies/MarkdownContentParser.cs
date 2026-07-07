using ContentOps.Import.Abstractions;
using ContentOps.Import.Models;

namespace ContentOps.Import.Strategies
{
    /// <summary>
    /// Стратегия парсинга данных из формата Markdown (упрощенный кастомный парсер).
    /// </summary>
    internal class MarkdownContentParser : IContentParser
    {
        public bool CanParse(string format)
        {
            return format.Trim().StartsWith("#");
        }

        public Article Parse(string rawData)
        {
            try
            {
                using (var reader = new StringReader(rawData))
                {
                    string titleLine = reader.ReadLine() ?? "# Без названия";
                    string authorLine = reader.ReadLine() ?? "@Аноним";
                    string content = reader.ReadToEnd();

                    return new Article
                    {
                        Id = Guid.NewGuid(),
                        Title = titleLine.Replace("#", "").Trim(),
                        Author = authorLine.Replace("@", "").Trim(),
                        Content = content.Trim()
                    };
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ошибка парсинга Markdown формата.", ex);
            }
        }
    }
}