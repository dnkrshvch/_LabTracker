namespace VT9ArchitectureDomain.Entities
{
    public class Student
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public DateTime DateOfBirth {  get; set; }
        public decimal IndividualPrice { get; set; }
        public string ImageFileName { get; set; }
        //Навигационные свойства
        public int GroupId { get; set; }
        public Group Group { get; set; }
    }
}
