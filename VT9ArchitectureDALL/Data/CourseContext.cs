using Microsoft.EntityFrameworkCore;
using VT9ArchitectureDomain.Entities;

namespace VT9ArchitectureDALL.Data
{
    public class CourseContext : DbContext
    {
        public CourseContext(DbContextOptions<CourseContext> options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Group> Groups { get; set; }
    }
}
