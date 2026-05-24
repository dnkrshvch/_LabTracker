using FP2ImportingExportingDataWPF.Models;
using Xceed.Drawing;
using System.IO;
using System.Reflection;
using Xceed.Document.NET;
using Xceed.Words.NET;

namespace FP2ImportingExportingDataWPF.Services
{
    public class WordService
    {
        private readonly AggregateService _aggregateService;

        public WordService()
        {
            _aggregateService = new AggregateService();
        }
        public void CreateDocument(string filePath, List<Product> products)
        {
            using var doc = DocX.Create(filePath);
            var result = _aggregateService.Aggregate(products);

            doc.InsertParagraph("Отчет по товарам").FontSize(20).Bold().Alignment = Alignment.center;
            doc.InsertParagraph($"Дата формирования: {DateTime.Now:dd MMMM yyyy}").Italic().Alignment = Alignment.center;
            doc.InsertParagraph("В таблице представлены наименования, категории, цены и количество товаров.").FontSize(11);
            doc.InsertParagraph();

            var table = doc.AddTable(products.Count + 1, 6);
            table.Design = TableDesign.LightShadingAccent1;

            string[] headers = { "№", "Наименование", "Категория", "Цена", "Количество", "Сумма" };
            for (int i = 0; i < headers.Length; i++) table.Rows[0].Cells[i].Paragraphs.First().Append(headers[i]).Bold();

            for (int i = 0; i < products.Count; i++)
            {
                var p = products[i];
                table.Rows[i + 1].Cells[0].Paragraphs.First().Append((i + 1).ToString());
                table.Rows[i + 1].Cells[1].Paragraphs.First().Append(p.Name);
                table.Rows[i + 1].Cells[2].Paragraphs.First().Append(p.Category);
                table.Rows[i + 1].Cells[3].Paragraphs.First().Append(p.Price.ToString("C"));
                table.Rows[i + 1].Cells[4].Paragraphs.First().Append(p.Quantity.ToString());
                table.Rows[i + 1].Cells[5].Paragraphs.First().Append((p.Price * p.Quantity).ToString("C"));
            }

            doc.InsertTable(table);
            doc.InsertParagraph($"Общая стоимость: {result.totalSum:C}").Bold().Color(Color.DarkGreen);

            doc.InsertParagraph($"Средняя цена: {result.avgPrice:C}").Bold().Color(Color.DarkBlue);
            doc.InsertParagraph($"Среднее количество: {result.avgQuantity:N2}").Bold().Color(Color.DarkBlue);

            string imgPath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "logo.png");
            if (File.Exists(imgPath))
            {
                var img = doc.AddImage(imgPath).CreatePicture(200, 100);
                doc.InsertParagraph().AppendPicture(img).Alignment = Alignment.center;
            }
            else
            {
                doc.InsertParagraph("(Место для изображения)")
                   .Italic()
                   .Color(Color.Gray).Alignment = Alignment.center;
            }

            doc.Save();
        }

        public List<Product> ImportFromWord(string filePath)
        {
            var products = new List<Product>();

            using var doc = DocX.Load(filePath);

            if (doc.Tables.Count == 0)
                return products; // нет таблиц — возвращаем пустой список

            var table = doc.Tables.FirstOrDefault(t =>
            t.Rows[0].Cells[1].Paragraphs[0].Text.Contains("Наименование"));// берем таблицу где заголовки совпадаю

            // начинаем со 2 строки (0 — заголовки)
            for (int i = 1; i < table.RowCount; i++)
            {
                try
                {
                    var row = table.Rows[i];

                    var name = row.Cells[1].Paragraphs[0].Text.Trim();
                    var category = row.Cells[2].Paragraphs[0].Text.Trim();

                    decimal.TryParse(
                        row.Cells[3].Paragraphs[0].Text.Replace("₽", "").Replace("$", "").Trim(),
                        out decimal price);

                    int.TryParse(
                        row.Cells[4].Paragraphs[0].Text.Trim(),
                        out int quantity);

                    if (string.IsNullOrWhiteSpace(name))
                        continue;

                    products.Add(new Product
                    {
                        Name = name,
                        Category = category,
                        Price = price,
                        Quantity = quantity,
                        AddedDate = DateTime.Now
                    });
                }
                catch
                {
                    // если строка некорректная — пропускаем
                    continue;
                }
            }

            return products;
        }
    }
}