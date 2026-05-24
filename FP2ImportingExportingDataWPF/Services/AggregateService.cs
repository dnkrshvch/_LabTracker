using FP2ImportingExportingDataWPF.Models;
using Newtonsoft.Json;
using System.IO;
using System.Linq;

namespace FP2ImportingExportingDataWPF.Services
{
    public class AggregateService
    {
        public List<Product> ReadCsv(string filePath)
        {
            var list = new List<Product>();
            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines.Skip(1)) // пропускаем заголовок
            {
                var parts = line.Split(',');
                if (parts.Length >= 4)
                {
                    list.Add(new Product
                    {
                        Name = parts[0],
                        Category = parts[1],
                        Price = decimal.TryParse(parts[2], out var price) ? price : 0,
                        Quantity = int.TryParse(parts[3], out var qty) ? qty : 0,
                        AddedDate = DateTime.Now
                    });
                }
            }
            return list;
        }

        public List<Product> ReadJson(string filePath)
        {
            var json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<List<Product>>(json) ?? new List<Product>();
        }

        // Аггрегация
        public (decimal totalSum, decimal avgPrice, double avgQuantity) Aggregate(List<Product> products)
        {
            var totalSum = Math.Round(products.Sum(x => x.Price * x.Quantity),2);
            var avgPrice = Math.Round(products.Any() ? products.Average(x => x.Price) : 0,2);
            var avgQuantity = Math.Round(products.Any() ? products.Average(x => x.Quantity) : 0,0);
            return (totalSum, avgPrice, avgQuantity);
        }
    }
}