using System.Configuration;
using System.Data;
using System.Windows;
using VisionApp.Service;
using VisionApp.Services;
using Microsoft.Extensions.DependencyInjection;

namespace VisionApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            var services = new ServiceCollection();

            services.AddSingleton<IDialogService, DialogService>();
            services.AddTransient<ViewModel>();
            services.AddTransient<MainWindow>();  // 容器会自动调用 MainWindow(ViewModel)

            ServiceProvider = services.BuildServiceProvider();

            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }

}
