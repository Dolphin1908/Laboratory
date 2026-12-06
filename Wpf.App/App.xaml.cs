using Chemistry.Features.Compounds.Main;
using Chemistry.Features.Dashboard;
using Chemistry.Features.PeriodicTable.Interfaces;
using Chemistry.Features.PeriodicTable.Main;
using Chemistry.Features.PeriodicTable.Models;
using Chemistry.Features.Shell;
using Chemistry.Providers.PeriodicTable;
using CommunityToolkit.Mvvm.Messaging;
using Core.Interfaces;
using Core.Messages;
using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using Physics.Features.Main;
using Shared.Infrastructure.Data;
using Shared.Services.Auth;
using Shared.Wpf.Windowing;
using System.IO;
using System.Windows;
using Teacher.Features.Dashboard;
using Toolkits.Features.Calculator;
using Toolkits.Features.Dashboard;
using Wpf.App.Features.Auth;
using Wpf.App.Features.ControlBar;
using Wpf.App.Features.Dashboard;
using Wpf.App.Features.Navigation;
using Wpf.App.Features.Shell;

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
            // 1. Dạy Dapper cách đọc Guid từ SQLite
            SqlMapper.AddTypeHandler(new GuidTypeHandler());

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
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
            var mongoConnectionString = config.GetSection("MongoDbSettings:ConnectionString").Value;
            var mongoClient = new MongoClient(mongoConnectionString);

            var services = new ServiceCollection();
            services.AddSingleton(config);

            services.AddSingleton<IMessenger>(WeakReferenceMessenger.Default);
            services.AddSingleton<IMongoClient>(mongoClient);

            // Services
            services.AddSingleton<IAuthService, AuthService>();

            // Data Repositories
            services.AddSingleton(typeof(IDataRepository<>), typeof(MongoRepository<>));

            // Shell View Models
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<NavigationViewModel>();
            services.AddSingleton<ControlBarViewModel>();
            services.AddTransient<DashboardViewModel>();
            services.AddTransient<AuthViewModel>();
            services.AddTransient<TeacherDashboardViewModel>();
            services.AddTransient<ToolkitsDashboardViewModel>();


            // Chemistry View Models
            services.AddTransient<ChemMainViewModel>();
            services.AddTransient<ChemDashboardViewModel>();
            services.AddTransient<PeriodicTableViewModel>();
            services.AddKeyedSingleton(typeof(IDataRepository<ElementModel>), "ChemDb", (sp, key) =>
            {
                return new SqliteRepository<ElementModel>(rawConnectionString);
            });
            
            services.AddScoped<IPeriodicTableProvider, PeriodicTableProvider>();

            services.AddTransient<CompoundViewModel>();

            // Physics View Models
            services.AddTransient<PhysicsMainViewModel>();

            // Toolkits View Models
            services.AddAppWindow<CalculatorWindow, CalculatorViewModel>(AppWindowKey.Calculator);

            services.AddSingleton<WindowManager>();
            services.AddTransient<MainWindow>();

            return services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ServiceProvider.GetRequiredService<WindowManager>();
            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();

            mainWindow.DataContext = ServiceProvider.GetRequiredService<MainViewModel>();

            mainWindow.Show();
        }
    }

}
