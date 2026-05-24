namespace FP4LoggingWPF.Services
{
    // интерфейс — определяет что сервис умеет делать, реализация в TestService
    public interface ITestService
    {
        void LogDebug(string userId);
        void LogInfo(string userId);
        void LogWarning(string userId);
        void LogError(string userId);
        void LogFatal(string userId);
        // Метод для запуска полного теста логирования
        void RunFullTest(string userId);
    }
}
