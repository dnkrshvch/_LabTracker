namespace DB6BookByWebApp.Models
{
    public class AddOrderViewModel
    {
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Today;
        public List<Customer> Customers { get; set; } = new();
        public List<Book> Books { get; set; } = new();
        public List<SelectedBook> SelectedBooks { get; set; } = new();
    }

    public class SelectedBook
    {
        public int BookId { get; set; }
        public int Quantity { get; set; }
    }
}