namespace VT8EnitityFramework.Models
{
    public class Student: ICloneable
    {
        public int StudentId { get; set; }
        public String FullName { get; set; }
        public int Age { get; set; }
        public decimal Payment { get; set; }
        public int GroupId { get; set; }
        public object Clone()
        {
            return MemberwiseClone();
        }
        public void Clone(ref Student target)
        {
            target.StudentId=StudentId;
            target.FullName=FullName;
            target.Age=Age;
            target.Payment=Payment;
            target.GroupId=GroupId;
        }
    }
}
