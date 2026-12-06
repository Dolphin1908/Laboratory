using Core.Messages;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace Shared.Wpf.Windowing
{
    public record WindowRegistration(AppWindowKey Key, Type WindowType, Type? ViewModelType = null);

    public static class WindowRegistrationExtensions
    {
        public static IServiceCollection AddAppWindow<TWindow, TViewModel>(this IServiceCollection services, AppWindowKey key) where TWindow : Window where TViewModel : class
        {
            services.AddTransient<TWindow>();
            services.AddTransient<TViewModel>();
            services.AddSingleton(new WindowRegistration(key, typeof(TWindow), typeof(TViewModel)));
            return services;
        }

        public static IServiceCollection AddAppWindow<IWindow>(this IServiceCollection services, AppWindowKey key) where IWindow : Window
        {
            services.AddTransient<IWindow>();
            services.AddSingleton(new WindowRegistration(key, typeof(IWindow)));
            return services;
        }
    }
}
