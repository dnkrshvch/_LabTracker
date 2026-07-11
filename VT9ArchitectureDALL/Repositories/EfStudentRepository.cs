using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using VT9ArchitectureDALL.Data;
using VT9ArchitectureDomain.Entities;
using VT9ArchitectureDomain.Interfaces;

namespace VT9ArchitectureDALL.Repositories
{
    public class EfStudentRepository : IRepository<Student>
    {
        private readonly CourseContext context;
        public readonly DbSet<Student> students;

        public EfStudentRepository(CourseContext context)
        {
            this.context = context;
            students = context.Students;
        }

        public void Create(Student entity)
        {
            students.Add(entity);
        }

        public bool Delete(int id)
        {
            var student = students.Find(id);
            if (student == null) return false;
            if (student.GroupId > 0)
            {
                context.Groups.Find(student.GroupId).Students.Remove(student);
            };
            students.Remove(student);
            return true;
        }

        public IQueryable<Student> Find(Expression<Func<Student, bool>> predicate)
        {
            return students.Where(predicate);
        }

        public Student Get(int id, params string[] includies)
        {
            IQueryable<Student> query = students;
            foreach (var include in includies) 
                query = query.Include(include);
            return query.First(s=>s.StudentId == id);
        }

        public IQueryable<Student> GetAll()
        {
            return students.AsQueryable();
        }

        public void Update(Student entity)
        {
            students.Update(entity);
        }
    }
}
