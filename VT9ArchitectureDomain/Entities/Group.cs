namespace VT9ArchitectureDomain.Entities
{
    public class Group
    {
        public int GroupId { get; set; }
        public string CourseName { get; set; }
        public DateTime Commerce { get; set; }
        public decimal BasePrice { get; set; }
        //Навигационное свойство
        public ICollection<Student> Students { get; set; }
    }
}
