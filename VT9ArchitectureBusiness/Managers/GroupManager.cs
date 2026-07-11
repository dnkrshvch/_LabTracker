using VT9ArchitectureBussines;
using VT9ArchitectureDomain.Entities;
using VT9ArchitectureDomain.Interfaces;

namespace VT9ArchitectureBusiness.Managers
{
    public class GroupManager : BaseManager
    {
        public GroupManager(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public IEnumerable<Group> Groups
        {
            get => groupRepository.GetAll();
        }

        public Group GetById(int id) => groupRepository.Get(id);

        public Group CreateGroup(Group group)
        {
            groupRepository.Create(group);
            unitOfWork.SaveChange();
            return group;
        }

        public void AddRange(List<Group> groups)
        {
            groups.ForEach(g => groupRepository.Create(g));
            unitOfWork.SaveChange();
        }

        public bool DeleteGroup(int id)
        {
            var result = groupRepository.Delete(id);
            if (!result) return false;
            unitOfWork.SaveChange();
            return true;
        }

        public void UpdateGroup(Group group)
        {
            groupRepository.Update(group);
            unitOfWork.SaveChange();
        }

        public void AddStudentToGroup(Student student, int groupId, bool hasDiscount)
        {
            var group = groupRepository.Get(groupId);
            student.IndividualPrice = hasDiscount ? group.BasePrice * (decimal)0.8 : group.BasePrice;
            student.GroupId = groupId;
            if (student.StudentId <= 0)
                studentRepository.Create(student);
            else
                studentRepository.Update(student);
            unitOfWork.SaveChange();
        }

        public void RemoveStudentFromGroup(Student student, int groupId)
        {
            var group = groupRepository.Get(groupId, "Students");
            group.Students.Remove(student);
            student.IndividualPrice = 0;
            groupRepository.Update(group);
            studentRepository.Update(student);
            unitOfWork.SaveChange();
        }

        public ICollection<Student> GetStudentsOfGroup(int groupId) => studentRepository
            .Find(s => s.GroupId == groupId)
            .ToList();
    }
}
