using Microsoft.Extensions.DependencyInjection;
using ContentOps.Approval.Services;

namespace ContentOps.Approval
{
    /// <summary>
    /// Класс расширения для регистрации сервиса рецензирования в общем DI-контейнере.
    /// </summary>
    public static class DependencyInjection
    {
        public static IServiceCollection AddApprovalService(this IServiceCollection services)
        {
            services.AddScoped<IApprovalApi, ApprovalService>();
            return services;
        }
    }
}