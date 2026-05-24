using FP4LoggingWPF.Models;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.IO;

namespace FP4LoggingWPF.Services
{
    // Реализация сервиса логирования
    public class TestService : ITestService
    {
        // абстракция логгера(в реальности работает через Serilog)
        private readonly ILogger<TestService> _logger;

        private readonly string _logFolder = "logs"; // папка логов

        // ILogger внедряется через DI (Dependency Injection)
        public TestService(ILogger<TestService> logger)
        {
            _logger = logger;
            Directory.CreateDirectory(_logFolder); // создаём папку, если нет
        }

        // универсальный метод логирования для всех уровней
        private void Log(string level, string message, string userId, long executionTimeMs = 0)
        {
            var entry = new LogEntry
            {
                Level = level,
                Message = message,
                UserId = userId,
                ExecutionTimeMs = executionTimeMs
            };

            // В зависимости от уровня вызываем соответствующий метод ILogger
            // {@LogEntry} означает: сериализовать объект как структуру
            switch (level.ToUpper())
            {
                case "DEBUG":
                    _logger.LogDebug("{@LogEntry}", entry);
                    break;
                case "INFO":
                    _logger.LogInformation("{@LogEntry}", entry);
                    break;
                case "WARNING":
                    _logger.LogWarning("{@LogEntry}", entry);
                    break;
                case "ERROR":
                    _logger.LogError("{@LogEntry}", entry);
                    break;
                case "FATAL":
                    _logger.LogCritical("{@LogEntry}", entry);
                    break;
                default:
                    _logger.LogInformation("{@LogEntry}", entry);
                    break;
            }
        }

        // методы-обёртки для удобства, они просто вызывают универсальный Log()
        public void LogDebug(string userId) => Log("DEBUG", "DEBUG кнопка нажата", userId);
        public void LogInfo(string userId) => Log("INFO", "INFO кнопка нажата", userId);
        public void LogWarning(string userId) => Log("WARNING", "WARNING кнопка нажата", userId);
        public void LogError(string userId) => Log("ERROR", "ERROR кнопка нажата", userId);
        public void LogFatal(string userId) => Log("FATAL", "FATAL кнопка нажата", userId);

        // метод, который последовательно вызывает все уровни
        public void RunFullTest(string userId)
        {
            // Stopwatch измеряет время выполнения
            var sw = Stopwatch.StartNew();

            LogDebug(userId);
            Thread.Sleep(100);
            LogInfo(userId);
            Thread.Sleep(100);
            LogWarning(userId);
            Thread.Sleep(100);
            LogError(userId);
            Thread.Sleep(100);
            LogFatal(userId);

            sw.Stop();

            // Логируем итог с временем выполнения
            Log("INFO", "FullTest завершён", userId, sw.ElapsedMilliseconds);
        }
    }
}