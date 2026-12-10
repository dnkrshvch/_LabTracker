using System.Runtime.InteropServices;

namespace CalendarCsh
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Type calType = Type.GetTypeFromProgID("MSCAL.Календарь.7");
            dynamic cal = Activator.CreateInstance(calType);
            Console.WriteLine("COM-объект календаря успешно создан.");
            int day0 = cal.Day;
            int month0 = cal.Month;
            Console.WriteLine("Начальное значение (get): {0:00}.{1:00}", day0, month0);
            Console.WriteLine("Введите день и месяц (например, 10.05 или 10 5). Для выхода введите exit.");
            while (true)
            {
                Console.Write("> ");
                string line = Console.ReadLine();
                if (line == null || line.Trim().ToLower() == "exit") break;
                string[] parts = line.Split(new[] { '.', ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 2 || !int.TryParse(parts[0], out int d) || !int.TryParse(parts[1], out int m))
                {
                    Console.WriteLine("Неверный формат. Пример: 10.05");
                    continue;
                }
                if (d < 1 || d > 31)
                {
                    Console.WriteLine("Ошибка диапазона: день должен быть от 1 до 31.");
                    continue;
                }
                if (m < 1 || m > 12)
                {
                    Console.WriteLine("Ошибка диапазона: месяц должен быть от 1 до 12.");
                    continue;
                }
                cal.Month = m; 
                cal.Day = d;
                int day = cal.Day;     
                int month = cal.Month;
                Console.WriteLine("Записано и прочитано (get): {0:00}.{1:00}", day, month);
            }
            Marshal.ReleaseComObject(cal);
        }
    }
}