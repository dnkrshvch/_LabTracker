using VT9ArchitectureDomain.Entities;
using VT9ArchitectureDomain.Interfaces;

namespace VT9ArchitectureData
{
    public class TestUnitOfWork : IUnitOfWork
    {
        private IRepository<Group> _groupRepository;
        private IRepository<Student> _studentRepository;
        private List<Group> _groups;
        private List<Student> _students;

        public TestUnitOfWork(string connString)
        {
            _groups = new List<Group>();
            _students = new List<Student>();
            _groupRepository = new GroupDataRepository(_groups);
            foreach(var group in _groups)
            {
                _students.AddRange(group.Students);
                _studentRepository = new StudentDataRepository(_students);
            }
        }

        public IRepository<Student> StudentRepository => _studentRepository;

        public IRepository<Group> GroupRepository => _groupRepository;

        public void SaveChange()
        {

        }
    }
}
    