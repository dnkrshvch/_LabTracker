namespace FP5InternationalConverterWPF.Models
{
    public enum UnitType
    {
        Meter,
        Kilometer,
        Mile,
        Foot
    }

    public class FinancialTransaction
    {
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public double Percentage { get; set; }
        public string Description { get; set; }
    }
}