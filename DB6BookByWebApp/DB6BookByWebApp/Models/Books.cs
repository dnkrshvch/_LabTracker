namespace DB6BookByWebApp.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Isbn { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
