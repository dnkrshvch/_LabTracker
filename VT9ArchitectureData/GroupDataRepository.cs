using System.Linq.Expressions;
using VT9ArchitectureDomain.Entities;
using VT9ArchitectureDomain.Interfaces;

namespace VT9ArchitectureData
{
    public class GroupDataRepository : IRepository<Group>
    {
        private readonly List<Group> _groups;
        public GroupDataRepository(List<Group> groups)
        {
            this._groups = groups;
            SetupData();
        }
        private void SetupData()
        {
            var s = 1;
            Random rnd = new Random();
            for (var i = 1; i <= 5; i++)
            {
                var group = new Group
                {
                    BasePrice = rnd.Next(1000, 5000),
                    Commerce = DateTime.Now + TimeSpan.FromDays(rnd.Next(10, 20)),
                    CourseName = $"Группа {i}",
                    GroupId = i
                };

                var students = new List<Student>();
                for (var j = 0; j < 10; j++)
                {
                    students.Add(new Student
                    {
                        GroupId = i,
                        DateOfBirth = DateTime.Now - TimeSpan.FromDays(rnd.Next(6000, 20000)),
                        StudentName = $"Студент {s}",
                        StudentId = s,
                        IndividualPrice = (decimal)((double)group.BasePrice * rnd.NextDouble())
                    });
                    s++;
                }

                group.Students = students;
                _groups.Add(group);
            }
        }

        public void Create(Group entity)
        {
            throw new NotImplementedException();
        }

        public bool Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IQueryable<Group> Find(Expression<Func<Group, bool>> predicate)
        {
            throw new NotImplementedException();
        }

        public Group Get(int id, params string[] includies)
        {
            return _groups.FirstOrDefault(g => g.GroupId == id);
        }

        public IQueryable<Group> GetAll()
        {
            return _groups.AsQueryable();
        }

        public void Update(Group entity)
        {
            throw new NotImplementedException();
        }
    }
}
