using Chemistry.Features.Main;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;
using Wpf.App.ViewModels;
using Wpf.App.Views;

namespace Wpf.App
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public IServiceProvider ServiceProvider { get; }

        public App()
        {
            ServiceProvider = ConfigureServices();
        }

        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            services.AddSingleton<IMessenger>(WeakReferenceMessenger.Default);

            services.AddSingleton<MainViewModel>();
            services.AddSingleton<NavigationViewModel>();
            services.AddSingleton<ControlBarViewModel>();

            services.AddTransient<DashboardViewModel>();
            services.AddTransient<ChemMainViewModel>();

            services.AddTransient<MainWindow>();

            return services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();

            mainWindow.DataContext = ServiceProvider.GetRequiredService<MainViewModel>();

            mainWindow.Show();
        }
    }

}
