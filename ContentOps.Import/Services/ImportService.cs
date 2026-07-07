using ContentOps.Import.Abstractions;
using ContentOps.Import.Models;
using ContentOps.Contracts;

namespace ContentOps.Import.Services
{
    internal class ImportService : IImportApi
    {
        private readonly IEnumerable<IContentParser> _parsers;
        private readonly IEventBus _eventBus;

        public ImportService(IEnumerable<IContentParser> parsers, IEventBus eventBus)
        {
            _parsers = parsers;
            _eventBus = eventBus;
        }

        public bool ImportRawContent(string rawData)
        {
            this.LogInfo("Начало обработки сырых данных...");

            // Ищем первый парсер, который вернет true в методе CanParse.
            // Если такого нет — вернется null. Знак ? указывает компилятору на возможный null.
            // Глубоко уверен что LINQ создает говнокод и нужен крайне редко. Не будем пладить делегаты и в целом мусорить.
            //IContentParser? matchedParser = System.Linq.Enumerable.FirstOrDefault(_parsers, parser => parser.CanParse(rawData));

            IContentParser? matchedParser = null;
            foreach (var parser in _parsers)
            {
                if (parser.CanParse(rawData))
                {
                    matchedParser = parser;
                    break;
                }
            }

            if (matchedParser == null)
                return false;

            try
            {
                Article article = matchedParser.Parse(rawData);

                this.LogInfo($"Успешно импортирована статья! ID: {article.Id}");

                _eventBus.Publish(new ContentImportedEvent(article.Id, article.Title, article.Content));

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
