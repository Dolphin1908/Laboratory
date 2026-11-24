using Core.Messages;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace Shared.Wpf.Windowing
{
    public record WindowRegistration(AppWindowKey Key, Type WindowType);

    public static class WindowRegistrationExtensions
    {
        public static IServiceCollection AddWindow<TWindow>(this IServiceCollection services, AppWindowKey key) where TWindow : Window
        {
            services.AddTransient<TWindow>();
            services.AddSingleton(new WindowRegistration(key, typeof(TWindow)));
            return services;
        }
    }
}
