using Microsoft.Extensions.DependencyInjection;
using ContentOps.Notification.Abstractions;
using ContentOps.Notification.Channels;
using ContentOps.Notification.Services;

namespace ContentOps.Notification
{
    /// <summary>
    /// Класс расширения для регистрации сервиса уведомлений.
    /// </summary>
    public static class DependencyInjection
    {
        public static IServiceCollection AddNotificationService(this IServiceCollection services)
        {
            services.AddScoped<INotificationChannel, EmailNotificationChannel>();
            services.AddScoped<INotificationChannel, FileLogNotificationChannel>();

            services.AddScoped<INotificationApi, NotificationService>();
            return services;
        }
    }
}