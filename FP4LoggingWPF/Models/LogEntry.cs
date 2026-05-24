namespace FP4LoggingWPF.Models
{
    // DTO (Data Transfer Object) — просто контейнер данных для логирования
    public class LogEntry
    {
        // Время создания записи (проставляется автоматически при создании объекта)
        public DateTime Timestamp { get; set; } = DateTime.Now;

        // Уровень логирования (DEBUG, INFO, WARNING и т.д.)
        public string Level { get; set; }

        // Текст сообщения
        public string Message { get; set; }

        // Идентификатор пользователя — помогает понять кто вызвал событие
        public string UserId { get; set; }

        // Время выполнения операции (используется в FullTest)
        public long ExecutionTimeMs { get; set; }
    }
}
