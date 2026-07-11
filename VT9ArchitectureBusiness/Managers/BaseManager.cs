using VT9ArchitectureDomain.Entities;
using VT9ArchitectureDomain.Interfaces;

namespace VT9ArchitectureBussines
{
    public class BaseManager
    {
        protected readonly IUnitOfWork unitOfWork;
        protected readonly IRepository<Student> studentRepository;
        protected readonly IRepository<Group> groupRepository;

        public BaseManager(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
            this.studentRepository = unitOfWork.StudentRepository;
            this.groupRepository = unitOfWork.GroupRepository;
        }
    }
}
