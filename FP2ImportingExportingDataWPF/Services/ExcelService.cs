using ClosedXML.Excel;
using FP2ImportingExportingDataWPF.Models;

namespace FP2ImportingExportingDataWPF.Services
{
    public class ExcelService
    {
        private readonly AggregateService _aggregateService;

        public ExcelService()
        {
            _aggregateService = new AggregateService();
        }

        public List<Product> OpenExcel(string filePath, string range)
        {
            var list = new List<Product>(); // список, куда будем складывать прочитанные товары
            using var file = new XLWorkbook(filePath); // автоматически закрывает после окончания метода
            var wsheet = file.Worksheet(1); // первый лист в книге

            foreach (var row in wsheet.Range(range).RowsUsed().Skip(1)) // (A:D), строки содержащие данные пропускает первую строку
            {
                try
                {
                    var name = row.Cell(1).GetString();
                    if (string.IsNullOrWhiteSpace(name)) continue; // пусто/пробелы пропускаем эту строку

                    row.Cell(3).TryGetValue<decimal>(out decimal price); // считать цену, безопасно преобразовать значение иначе 0
                    row.Cell(4).TryGetValue<int>(out int qty);

                    list.Add(new Product
                    {
                        Name = name,
                        Category = row.Cell(2).GetString(),
                        Price = price,
                        Quantity = qty,
                        AddedDate = DateTime.Now
                    });
                }
                catch
                {
                    // строка некорректная, пропускаем
                    continue;
                }
            }

            return list;
        }

        public void SaveToExcel(string filePath, List<Product> products)
        {
            using var newFile = new XLWorkbook();
            var wsheet = newFile.Worksheets.Add("Товары");


            string[] headers = { "Наименование", "Категория", "Цена", "Количество" };

            for (int col = 1; col <= headers.Length; col++)
            {
                // форматирование
                wsheet.Cell(1, col).Value = headers[col - 1]; // устанавливаем текст заголовка
            }

            for (int i = 0; i < products.Count; i++)
            {
                var currentProd = products[i];
                int row = i + 2;
                wsheet.Cell(row, 1).Value = currentProd.Name;
                wsheet.Cell(row, 2).Value = currentProd.Category;
                wsheet.Cell(row, 3).Value = (double)currentProd.Price;
                wsheet.Cell(row, 4).Value = currentProd.Quantity;
            }

            newFile.SaveAs(filePath);
        }

        // создаем отчет
        public void CreateReport(string filePath, List<Product> products)
        {
            using var newFile = new XLWorkbook();
            var wsheet = newFile.Worksheets.Add("Отчет");

            string[] headers = { "№", "Товар", "Категория", "Цена", "Количество", "Сумма" };
            for (int col = 1; col <= headers.Length; col++)
            {
                // форматирование
                wsheet.Cell(1, col).Value = headers[col - 1]; // устанавливаем текст заголовка
                wsheet.Cell(1, col).Style.Font.Bold = true; // жирный
                wsheet.Cell(1, col).Style.Fill.BackgroundColor = XLColor.LightGray; // фон
                wsheet.Cell(1, col).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center; // по центру
            }

            // 
            for (int i = 0; i < products.Count; i++)
            {
                var currentProd = products[i]; // текущий товар
                int row = i + 2; // где будут данные
                wsheet.Cell(row, 1).Value = row - 1; // номер строки
                wsheet.Cell(row, 2).Value = currentProd.Name;
                wsheet.Cell(row, 3).Value = currentProd.Category;
                wsheet.Cell(row, 4).Value = (double)currentProd.Price;
                wsheet.Cell(row, 5).Value = currentProd.Quantity;
                wsheet.Cell(row, 6).FormulaA1 = $"=D{row}*E{row}"; // умножаем цену на количество

                wsheet.Range(row, 1, row, 6).Style.Border.OutsideBorder = XLBorderStyleValues.Thin; // внешняя граница строки
                wsheet.Range(row, 1, row, 6).Style.Border.InsideBorder = XLBorderStyleValues.Thin; // линии между колонками внутри строки
            }


            if (products.Count > 0)
            {
                var result = _aggregateService.Aggregate(products);
                int lastRow = products.Count + 2;
                wsheet.Cell(lastRow, 1).Value = "ИТОГО:"; // в 1 колонке этой строки пишем «ИТОГО:
                wsheet.Cell(lastRow, 1).Style.Font.Bold = true;
                wsheet.Cell(lastRow, 6).Value = (double)result.totalSum; // считаем сумму
                wsheet.Range(lastRow, 1, lastRow, 6).Style.Border.OutsideBorder = XLBorderStyleValues.Thick; // толстая граница
                wsheet.Cell(lastRow + 1, 1).Value = "Средняя цена:";
                wsheet.Cell(lastRow + 1, 2).Value = (double)result.avgPrice;

                wsheet.Cell(lastRow + 2, 1).Value = "Среднее количество:";
                wsheet.Cell(lastRow + 2, 2).Value = result.avgQuantity;
            }

            wsheet.SheetView.FreezeRows(1); // замораживаем 1 строку с заголовками
            wsheet.Columns().AdjustToContents(); // подгоняем ширину под содержимое
            newFile.SaveAs(filePath); // сохраняем
        }
    }
}