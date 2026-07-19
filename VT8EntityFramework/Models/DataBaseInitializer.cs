using System.Data.Entity;

namespace VT8EnitityFramework.Models
{
    public class DataBaseInitializer : DropCreateDatabaseIfModelChanges<EntityContext>
    {
        protected override void Seed(EntityContext context)
        {
            context.Students.AddRange(new Student[]
            {
                new Student{ FullName="Jogn Smith", Age=23, Payment=234, GroupId=2},
                new Student{ FullName="Uncle Benz", Age=80, Payment=231, GroupId=2},
                new Student{ FullName="Papa Jones", Age=36, Payment=532, GroupId=1},
            });
        }
    }
}
