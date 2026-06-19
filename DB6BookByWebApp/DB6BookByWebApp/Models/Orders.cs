namespace DB6BookByWebApp.Models
{
    public class Orders
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; } 
        public decimal TotalAmount { get; set; } 
        public string Status { get; set; } = "new"; 
        public Customer? Customer { get; set; }
    }
}
