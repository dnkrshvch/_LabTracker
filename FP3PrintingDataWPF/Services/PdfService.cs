using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using FP3PrintingDataWPF.Models;
using System.Globalization;
using System.IO;
using System.Windows;

namespace FP3PrintingDataWPF.Services
{
    public class PdfService
    {

        public void ExportPdf(string path, IEnumerable<Sale> sales, StatisticsResult stats)
        {
            var belarusCulture = new CultureInfo("be-BY"); // бел. подпись сумм
            using var writer = new PdfWriter(path); // создаем писатель PDF в файл path
            using var pdf = new PdfDocument(writer); // создаем объект PDF документа
            using var document = new Document(pdf); // контейнер для элементов документа

            document.SetMargins(10, 10, 10, 10); // устанавливаем отступы страницы

            string fontPath = Environment.GetFolderPath(Environment.SpecialFolder.Fonts); // пути к системным шрифтам Windows
            var fontRegular = PdfFontFactory.CreateFont(Path.Combine(fontPath, "arial.ttf"), "Identity-H");
            var fontBold = PdfFontFactory.CreateFont(Path.Combine(fontPath, "arialbd.ttf"), "Identity-H");

            // Заголовок
            document.Add(new Paragraph("ОТЧЕТ ПО ПРОДАЖАМ")
                .SetFont(fontBold)
                .SetFontSize(18)
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
            );

            // Дата
            document.Add(new Paragraph($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}")
                .SetFont(fontRegular)
                .SetFontSize(10)
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.RIGHT)
                .SetMarginBottom(20)
            );

            // Таблица продаж
            var salesTable = new Table(UnitValue.CreatePercentArray(new float[] { 3, 4, 3, 2, 2, 1, 2 })).UseAllAvailableWidth();

            string[] headers = { "Товар", "Модель", "Артикул", "Категория", "Цена", "Кол-во", "Дата" };
            foreach (var h in headers)
                salesTable.AddHeaderCell(new Cell()
                    .Add(new Paragraph(h)
                    .SetFont(fontBold))
                    .SetPadding(2)
                    .SetBackgroundColor(ColorConstants.LIGHT_GRAY));

            foreach (var s in sales)
            {
                salesTable.AddCell(CreateCell(s.Product, fontRegular, 10));
                salesTable.AddCell(CreateCell(s.Model, fontRegular, 10));
                salesTable.AddCell(CreateCell(s.Article, fontRegular, 10));
                salesTable.AddCell(CreateCell(s.Category, fontRegular, 10));
                salesTable.AddCell(CreateCell(s.Price.ToString("C", belarusCulture), fontRegular, 10));
                salesTable.AddCell(CreateCell(s.Quantity.ToString(), fontRegular, 10));
                salesTable.AddCell(CreateCell(s.DateOrder.ToString("dd.MM.yyyy"), fontRegular, 10));
            }

            document.Add(salesTable);

            // Блок статистики
            document.Add(new Paragraph("\nСТАТИСТИКА").SetFont(fontBold).SetFontSize(10).SetMarginTop(5));
            var statsTable = new Table(UnitValue.CreatePercentArray(new float[] { 3, 2 })).UseAllAvailableWidth();

            statsTable.AddCell(new Cell().Add(new Paragraph("Показатель").SetFont(fontBold)).SetBackgroundColor(ColorConstants.LIGHT_GRAY));
            statsTable.AddCell(new Cell().Add(new Paragraph("Значение").SetFont(fontBold)).SetBackgroundColor(ColorConstants.LIGHT_GRAY));

            void AddStat(string label, string value) => statsTable.AddCell(new Cell().Add(new Paragraph(label).SetFont(fontRegular)))
                                                                  .AddCell(new Cell().Add(new Paragraph(value).SetFont(fontRegular)));

            AddStat("Общая сумма продаж", stats.TotalSales.ToString("C", belarusCulture));
            AddStat("Средняя цена", stats.AveragePrice.ToString("C", belarusCulture));
            AddStat("Максимальная цена", stats.MaxPrice.ToString("C", belarusCulture));
            AddStat("Минимальная цена", stats.MinPrice.ToString("C", belarusCulture));
            AddStat("Общее количество", stats.TotalQuantity.ToString());

            document.Add(statsTable);
        }
        private Cell CreateCell(string text, PdfFont font, float fontSize)
        {
            return new Cell()
                .Add(new Paragraph(text).SetFont(font).SetFontSize(fontSize))
                .SetPadding(0); // Уменьшаем внутренние отступы для узких строк
        }
    }
}