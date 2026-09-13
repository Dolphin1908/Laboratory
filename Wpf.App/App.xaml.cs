using System.IO;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Data.Sqlite;
using CommunityToolkit.Mvvm.Messaging;

using Core.Interfaces;

using Wpf.App.Features.ControlBar;
using Wpf.App.Features.Dashboard;
using Wpf.App.Features.Navigation;
using Wpf.App.Features.Shell;
using Wpf.App.Infrastructure.Data;

using Chemistry.Features.Dashboard;
using Chemistry.Features.PeriodicTable.Interfaces;
using Chemistry.Features.PeriodicTable.Main;
using Chemistry.Features.PeriodicTable.Models;
using Chemistry.Providers.PeriodicTable;

using Chemistry.Features.Compounds.Main;

using Physics.Features.Main;
using Chemistry.Features.Shell;
using Shared.Services.Auth;
using Wpf.App.Features.Auth;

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
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .Build();

            var rawConnectionString = config.GetConnectionString("ChemSqlite")
                ?? "Data Source=Resources/Databases/chem.db;Cache=Shared;";

            var connectionStringBuilder = new SqliteConnectionStringBuilder(rawConnectionString);
            if (!string.IsNullOrWhiteSpace(connectionStringBuilder.DataSource) && !Path.IsPathRooted(connectionStringBuilder.DataSource))
            {
                connectionStringBuilder.DataSource = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, connectionStringBuilder.DataSource));
            }

            var services = new ServiceCollection();
            services.AddSingleton(config);

            services.AddSingleton<IMessenger>(WeakReferenceMessenger.Default);
            services.AddSingleton<IAuthService, AuthService>();

            // Shell View Models
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<NavigationViewModel>();
            services.AddSingleton<ControlBarViewModel>();
            services.AddTransient<DashboardViewModel>();
            services.AddTransient<AuthViewModel>();


            // Chemistry View Models
            services.AddTransient<ChemMainViewModel>();
            services.AddTransient<ChemDashboardViewModel>();
            services.AddTransient<PeriodicTableViewModel>();
            services.AddKeyedScoped<IDataRepository<ElementModel>>(
                    "ChemDb",
                    (serviceProvider, key) => new SqliteRepository<ElementModel>(connectionStringBuilder.ToString()));
            services.AddScoped<IPeriodicTableProvider, PeriodicTableProvider>();

            services.AddTransient<CompoundViewModel>();

            // Physics View Models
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
