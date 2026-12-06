using Microsoft.Extensions.DependencyInjection;
using Toolkits.Features.Calculator;
using Toolkits.Features.Dashboard;
using Toolkits.Features.Shell;
using Shared.Wpf.Windowing;
using Core.Messages;

namespace Toolkits
{
    public static class ToolkitsModuleExtensions
    {
        public static IServiceCollection AddToolkitsModule(this IServiceCollection services)
        {
            services.AddSingleton<ToolkitsMainViewModel>();
            services.AddTransient<ToolkitsDashboardViewModel>();

            services.AddTransient<CalculatorViewModel>();
            services.AddAppWindow<CalculatorWindow>(AppWindowKey.Calculator);

            return services;
        }
    }
}
