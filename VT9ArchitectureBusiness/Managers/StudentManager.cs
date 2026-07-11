using System.Linq.Expressions;
using VT9ArchitectureBussines;
using VT9ArchitectureDomain.Entities;
using VT9ArchitectureDomain.Interfaces;

namespace VT9ArchitectureBusiness.Managers
{
    public class StudentManager : BaseManager
    {
        public StudentManager(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
        #region basic CRUD operation
        public bool DeleteStudents(int id)
        {
            var result = studentRepository.Delete(id);
            if (!result) return false;
            unitOfWork.SaveChange();
            return true;
        }

        public IEnumerable<Student> FindStudent(Expression<Func<Student, bool>> predicate) =>
            studentRepository.Find(predicate);

        public Student GetStudentById(int id) => studentRepository.Get(id);

        public IEnumerable<Student> GetAllStudent() => studentRepository.GetAll();

        public void UpdateStudent(Student student)
        {
            studentRepository.Update(student);
            unitOfWork.SaveChange();
        }
        #endregion
    }
}
