using FP4LoggingWPF.Services;
using FP4LoggingWPF.ViewModels;
using FP4LoggingWPF.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using System.Windows;

namespace FP4LoggingWPF
{
    public partial class App : Application
    {
        // Host — контейнер зависимостей и инфраструктуры
        private IHost _host;
        private const string LogFolder = "logs"; // папка с логами
        protected override void OnStartup(StartupEventArgs e)
        {
            // загружаем конфигурацию из appsettings.json
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // настраиваем Serilog на основе конфигурации
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration) 
                .CreateLogger();

            // создание Host только для DI (он управляет DI и логированием)
            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // убираем стандартные логгеры
                    services.AddLogging(FP4LoggingWPFBuilder =>
                    {
                        FP4LoggingWPFBuilder.ClearProviders(); // убираем все стандартные провайдеры
                        FP4LoggingWPFBuilder.AddSerilog(dispose: true); // теперь только Serilog (как единственный логгер)
                    });
                    // регистрируем сервис логирования
                    services.AddTransient<ITestService, TestService>();

                    // регистрируем ViewModel и Window
                    services.AddSingleton<MainViewModel>();
                    services.AddSingleton<MainWindow>();
                })
                .Build();

            // получаем окно через DI
            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            mainWindow.DataContext = _host.Services.GetRequiredService<MainViewModel>();
            // показываем главное окно
            mainWindow.Show();

            base.OnStartup(e);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            // обязательно закрываем логгер, чтобы дописались все буферы
            Log.CloseAndFlush();
            // освобождаем ресурсы Host
            _host?.Dispose();
            base.OnExit(e);
        }
    }
}