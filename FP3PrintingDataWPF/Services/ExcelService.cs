using ClosedXML.Excel;
using FP3PrintingDataWPF.Models;

namespace FP3PrintingDataWPF.Services
{
    public class ExcelService
    {
        public List<Sale> OpenExcel(string filePath, string range)
        {
            var list = new List<Sale>(); // список, куда будем складывать прочитанные товары
            using var file = new XLWorkbook(filePath); // автоматически закрывает после окончания метода
            var wsheet = file.Worksheet(1); // первый лист в книге

            foreach (var row in wsheet.Range(range).RowsUsed().Skip(1)) // (A:D), строки содержащие данные пропускает первую строку
            {
                try
                {
                    var product = row.Cell(1).GetString();
                    if (string.IsNullOrWhiteSpace(product)) continue; // пусто/пробелы пропускаем эту строку

                    row.Cell(5).TryGetValue<decimal>(out decimal price); // считать цену, безопасно преобразовать значение иначе 0
                    row.Cell(6).TryGetValue<int>(out int qty);

                    list.Add(new Sale
                    {
                        Product = product,
                        Model = row.Cell(2).GetString(),
                        Article = row.Cell(3).GetString(),
                        Category = row.Cell(4).GetString(),
                        Price = price,
                        Quantity = qty,
                        DateOrder = row.Cell(7).GetDateTime(),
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

    }
}
