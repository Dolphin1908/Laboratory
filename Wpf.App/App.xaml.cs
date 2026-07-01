using System.Configuration;
using System.Data;
using System.Windows;

using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;

using Wpf.App.Features.Shell;
using Wpf.App.Features.ControlBar;
using Wpf.App.Features.Navigation;
using Wpf.App.Features.Dashboard;

using Chemistry.Features.Main;
using Physics.Features.Main;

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
            services.AddTransient<PhysicsMainViewModel>();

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
