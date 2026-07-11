using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using VT9ArchitectureDALL.Data;
using VT9ArchitectureDomain.Entities;
using VT9ArchitectureDomain.Interfaces;

namespace VT9ArchitectureDALL.Repositories
{
    public class EfGroupRepository : IRepository<Group>
    {
        public readonly DbSet<Group> groups;
        public EfGroupRepository(CourseContext courseContext)
        {
            groups = courseContext.Groups;
        }

        public void Create(Group entity)
        {
            groups.Add(entity);
        }

        public bool Delete(int id)
        {
            var group = groups.Find(id);
            if (group == null) return false;
            groups.Remove(group);
            return true;
        }

        public IQueryable<Group> Find(Expression<Func<Group, bool>> predicate)
        {
            throw new NotImplementedException();
        }

        public Group Get(int id, params string[] includies)
        {
            IQueryable<Group> query = groups;
            foreach (var include in includies) query = query.Include(include);
            return query.First(g=>g.GroupId ==id);
        }

        public IQueryable<Group> GetAll()
        {
            return groups.AsQueryable();
        }

        public void Update(Group entity)
        {
            groups.Update(entity);
        }
    }
}
