namespace DB6BookByWebApp.Models
{
    public class EditOrderViewModel
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public List<Customer> Customers { get; set; } = new();
        public List<OrderItemEditModel> CurrentItems { get; set; } = new();
    }

    public class OrderItemEditModel
    {
        public int BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Subtotal => Quantity * Price;
    }
}