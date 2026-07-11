using Microsoft.EntityFrameworkCore;
using VT9ArchitectureDALL.Data;
using VT9ArchitectureDomain.Entities;
using VT9ArchitectureDomain.Interfaces;

namespace VT9ArchitectureDALL.Repositories
{
    public class EfUnitOfWork : IUnitOfWork
    {
        private readonly CourseContext context;
        private IRepository<Student> studentsRepository;
        private IRepository<Group> groupsRepository;

        public EfUnitOfWork(string connectionString)
        {
            var options = new DbContextOptionsBuilder<CourseContext>()
                .UseSqlServer(connectionString)
                .Options;

            context = new CourseContext(options);
            context.Database.EnsureCreated();
        }

        public IRepository<Student> StudentRepository => studentsRepository ??= new EfStudentRepository(context);

        public IRepository<Group> GroupRepository => groupsRepository ??= new EfGroupRepository(context);

        public void SaveChange()
        {
            context.SaveChanges();
        }
    }
}
