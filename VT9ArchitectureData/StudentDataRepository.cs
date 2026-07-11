using System.Linq.Expressions;
using VT9ArchitectureDomain.Entities;
using VT9ArchitectureDomain.Interfaces;

namespace VT9ArchitectureData
{
    public class StudentDataRepository : IRepository<Student>
    {
        private readonly List<Student> _students;
        public StudentDataRepository(List<Student> students)
        {
            this._students = students;
        }
        public void Create(Student entity)
        {
            throw new NotImplementedException();
        }

        public bool Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IQueryable<Student> Find(Expression<Func<Student, bool>> predicate)
        {
            Func<Student, bool> filter = predicate.Compile();
            return _students.Where(filter).AsQueryable();
        }

        public Student Get(int id, params string[] includies)
        {
            throw new NotImplementedException();
        }

        public IQueryable<Student> GetAll()
        {
            throw new NotImplementedException();
        }

        public void Update(Student entity)
        {
            throw new NotImplementedException();
        }
    }
}
