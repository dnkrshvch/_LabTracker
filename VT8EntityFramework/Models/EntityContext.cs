using System.Data.Entity;

namespace VT8EnitityFramework.Models
{
    public class EntityContext : DbContext
    {
        public EntityContext() : base("DefaultConnection")
        {
            Database.SetInitializer(new DataBaseInitializer());
        }
        public DbSet<Student> Students { get; set; }
    }
}
