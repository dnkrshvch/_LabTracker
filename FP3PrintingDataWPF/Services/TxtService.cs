using FP3PrintingDataWPF.Models;
using System.Globalization;
using System.IO;
using System.Text;


namespace FP3PrintingDataWPF.Services
{
    public class TxtService
    {
        public void ExportTxt(string path, IEnumerable<Sale> sales, StatisticsResult stats)
        {
            var belarusCulture = new CultureInfo("be-BY");
            var sb = new StringBuilder();

            sb.AppendLine("ОТЧЕТ ПО ПРОДАЖАМ");
            sb.AppendLine($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine(new string('=', 80));
            sb.AppendLine();

            sb.AppendLine("Товар | Модель | Артикул | Категория | Цена | Кол-во | Дата");
            sb.AppendLine(new string('-', 80));

            foreach (var s in sales)
            {
                sb.AppendLine(
                    $"{s.Product} | {s.Model} | {s.Article} | {s.Category} | " +
                    $"{s.Price.ToString("C", belarusCulture)} | {s.Quantity} | {s.DateOrder:dd.MM.yyyy}"
                );
            }

            sb.AppendLine();
            sb.AppendLine(new string('=', 80));
            sb.AppendLine("СТАТИСТИКА");
            sb.AppendLine(new string('-', 80));

            sb.AppendLine($"Общая сумма продаж: {stats.TotalSales.ToString("C", belarusCulture)}");
            sb.AppendLine($"Средняя цена: {stats.AveragePrice.ToString("C", belarusCulture)}");
            sb.AppendLine($"Максимальная цена: {stats.MaxPrice.ToString("C", belarusCulture)}");
            sb.AppendLine($"Минимальная цена: {stats.MinPrice.ToString("C", belarusCulture)}");
            sb.AppendLine($"Общее количество: {stats.TotalQuantity}");

            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }
    }
}
