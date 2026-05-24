using FP3PrintingDataWPF.Models;
using System.Linq;

namespace FP3PrintingDataWPF.Services
{
    public class StatisticsService
    {
        public StatisticsResult CalculateStatistics(IEnumerable<Sale> sales)
        {
            if (!sales.Any()) return new StatisticsResult();

            var prices = sales.Select(s => s.Price);
            var quantities = sales.Select(s => s.Quantity);

            return new StatisticsResult
            {
                TotalSales = sales.Sum(s => s.Price * s.Quantity),
                AveragePrice = prices.Average(),
                MaxPrice = prices.Max(),
                MinPrice = prices.Min(),
                TotalQuantity = quantities.Sum()
            };
        }
    }

    public class StatisticsResult
    {
        public decimal TotalSales { get; set; }
        public decimal AveragePrice { get; set; }
        public decimal MaxPrice { get; set; }
        public decimal MinPrice { get; set; }
        public int TotalQuantity { get; set; }
    }
}