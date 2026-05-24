namespace FP3PrintingDataWPF.Models
{
    public class Sale
    {
        public string Product { get; set; }
        public string Model { get; set; }
        public string Article { get; set; }
        public string Category {  get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public DateTime DateOrder { get; set; }
    }
}
