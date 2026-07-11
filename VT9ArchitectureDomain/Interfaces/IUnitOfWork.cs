using VT9ArchitectureDomain.Entities;

namespace VT9ArchitectureDomain.Interfaces
{
    public interface IUnitOfWork
    {
        IRepository<Student> StudentRepository { get; }
        IRepository<Group> GroupRepository { get; }
        void SaveChange();
    }
}
