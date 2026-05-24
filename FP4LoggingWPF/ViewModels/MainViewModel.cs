using System.Windows.Input;
using FP4LoggingWPF.Services;

namespace FP4LoggingWPF.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly ITestService _testService; // сервис логирования внедряется через DI (App.cs его регистрирует)
        private string _userId = "User-123"; // текущий пользователь
        private string _statusMessage = "Готов"; // сообщение статуса в UI
        private bool _isRunning; // флаг выполнения теста

        public MainViewModel(ITestService testService)
        {
            _testService = testService;
            // команды кнопок, мост между кнопками XAML и методами ViewModel
            DebugCommand = new RelayCommand(async _ => await ExecuteFP4LoggingWPFAsync("DEBUG", () => _testService.LogDebug(UserId), "DEBUG лог показан в дебагере"));
            InfoCommand = new RelayCommand(async _ => await ExecuteFP4LoggingWPFAsync("INFO", () => _testService.LogInfo(UserId), "INFO лог показан в дебагере"));
            WarningCommand = new RelayCommand(async _ => await ExecuteFP4LoggingWPFAsync("WARNING", () => _testService.LogWarning(UserId), "WARNING лог успешно записан в файл"));
            ErrorCommand = new RelayCommand(async _ => await ExecuteFP4LoggingWPFAsync("ERROR", () => _testService.LogError(UserId), "ERROR лог успешно записан в файл"));
            FatalCommand = new RelayCommand(async _ => await ExecuteFP4LoggingWPFAsync("FATAL", () => _testService.LogFatal(UserId), "FATAL лог успешно записан в файл"));
            // Команда запуска полного теста
            RunTestCommand = new RelayCommand(async _ => await ExecuteFullTestAsync());
        }

        // свойства с уведомлением UI (при изменении вызывается OnPropertyChanged(), чтобы WPF обновил интерфейс)
        public string UserId
        {
            get => _userId;
            set { _userId = value; OnPropertyChanged(); }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        public bool IsRunning
        {
            get => _isRunning;
            set { _isRunning = value; OnPropertyChanged(); }
        }

        // команды для привязки в XAML
        public ICommand DebugCommand { get; }
        public ICommand InfoCommand { get; }
        public ICommand WarningCommand { get; }
        public ICommand ErrorCommand { get; }
        public ICommand FatalCommand { get; }
        public ICommand RunTestCommand { get; }

        // Универсальный метод для любого типа логирования
        private async Task ExecuteFP4LoggingWPFAsync(string level, Action action, string successMessage)
        {
            try
            {
                // началось выполнение
                StatusMessage = $"Выполняется {level} логирование...";

                action(); // сервис логирования

                StatusMessage = successMessage; // текст для UI, об успешном завершении

                await Task.Delay(3000); // ждём 3 секунды

                if (!IsRunning) // если в это время не запущен полный тест, в исходное состояние
                    StatusMessage = "Готов";
            }
            catch (Exception ex)
            {
                // любая ошибка показывается в статусе
                StatusMessage = $"Ошибка: {ex.Message}";
            }
        }

        private async Task ExecuteFullTestAsync()
        {
            // защита от повторного запуска
            if (IsRunning)
            {
                StatusMessage = "Тест уже выполняется, подождите...";
                return;
            }

            try
            {
                IsRunning = true;
                StatusMessage = "Выполняется полный тест логирования...";


                // запускаем RunFullTest в фоновом потоке, чтобы не блокировать UI
                await Task.Run(() => _testService.RunFullTest(UserId));

                StatusMessage = "Полный тест завершен. Все логи записаны";

                await Task.Delay(3000);

                StatusMessage = "Готов";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка: {ex.Message}";
            }
            finally
            {
                // сбрасываем флаг в любом случае
                IsRunning = false;
            }
        }
    }
}

