using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ContentOps.Import;
using ContentOps.Approval;
using ContentOps.Notification;
using ContentOps.Contracts;

namespace ContentOps.Core
{
    /// <summary>
    /// Главная точка входа в систему ContentOps.
    /// Отвечает за инициализацию, конфигурацию контейнера и запуск конвейера.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Точка запуска консольного приложения.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        public static void Main(string[] args)
        {
            LoggerExtensions.LogInfo("Program", "=== Инициализация системы ContentOps ===");

            IHostBuilder hostBuilder = Host.CreateDefaultBuilder(args);
            hostBuilder.ConfigureServices(ConfigureApplicationServices);
            using IHost host = hostBuilder.Build();
            ExecutePipeline(host.Services);

            LoggerExtensions.LogInfo("Program", "=== Работа ядра завершена ===");
        }

        /// <summary>
        /// Конфигурирует и регистрирует все зависимости и сервисы в DI-контейнере.
        /// </summary>
        /// <param name="services">Коллекция сервисов для регистрации зависимостей.</param>
        private static void ConfigureApplicationServices(IServiceCollection services)
        {
            services.AddSingleton<IEventBus, InMemoryEventBus>();
            services.AddImportService();
            services.AddApprovalService();
            services.AddNotificationService();
        }

        /// <summary>
        /// Устанавливает межсервисные подписки в шине событий и запускает обработку тестовых данных.
        /// </summary>
        /// <param name="serviceProvider">Провайдер сервисов для извлечения настроенных зависимостей.</param>
        private static void ExecutePipeline(IServiceProvider serviceProvider)
        {
            using (IServiceScope scope = serviceProvider.CreateScope())
            {
                IServiceProvider provider = scope.ServiceProvider;

                var eventBus = provider.GetRequiredService<IEventBus>();
                var importApi = provider.GetRequiredService<IImportApi>();
                var approvalApi = provider.GetRequiredService<IApprovalApi>();
                var notificationApi = provider.GetRequiredService<INotificationApi>();

                LoggerExtensions.LogInfo("Program", "=== Настройка подписок в шине событий ===");

                eventBus.Subscribe<ContentImportedEvent>(@event =>
                {
                    approvalApi.ProcessImportedContent(@event.ContentId, @event.Title, @event.Content);
                });

                eventBus.Subscribe<ContentApprovedEvent>(@event =>
                {
                    notificationApi.SendNotification($"Статья '{@event.Title}' успешно опубликована!");
                });

                LoggerExtensions.LogInfo("Program", "=== Загрузка данных для конвейера ===");

                string filePath = "article.md";

                if (!File.Exists(filePath))
                {
                    LoggerExtensions.LogError("Program", $"Файл {filePath} не найден в выходном каталоге!");
                    return;
                }

                string markdownInput = File.ReadAllText(filePath);

                LoggerExtensions.LogInfo("Program", $"Данные успешно считаны из файла: {filePath}");

                importApi.ImportRawContent(markdownInput);
            }
        }

    }
}