using Microsoft.Extensions.DependencyInjection;
using ContentOps.Import.Services;
using ContentOps.Import.Abstractions;
using ContentOps.Import.Strategies;

namespace ContentOps.Import
{
    /// <summary>
    /// Класс расширения для регистрации сервиса импорта в общем DI-контейнере.
    /// </summary>
    public static class DependencyInjection
    {
        public static IServiceCollection AddImportService(this IServiceCollection services)
        {
            services.AddScoped<IContentParser, JsonContentParser>();
            services.AddScoped<IContentParser, MarkdownContentParser>();

            services.AddScoped<IImportApi, ImportService>();
            return services;
        }
    }
}
