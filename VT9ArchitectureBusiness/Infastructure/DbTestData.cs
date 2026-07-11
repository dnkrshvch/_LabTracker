using VT9ArchitectureBusiness.Managers;
using VT9ArchitectureDomain.Entities;

namespace VT9ArchitectureBusiness.Infastructure
{
    public static class DbTestData
    {
        public static void SetupData(GroupManager groupManager)
        {
            //Добавление групп
            groupManager.AddRange(new List<Group>
            {
                new Group
                {
                    BasePrice = 100,
                    Commerce = new DateTime(2018, 01, 20),
                    CourseName = "Знакомство с Adobe Photoshop"
                },
                new Group
                {
                    BasePrice = 150,
                    Commerce = new DateTime(2018, 03, 12),
                    CourseName = "Знакомство с Excel"
                },
            });
            var groups = groupManager.Groups.ToArray();
            //Добавление студентов
            groupManager.AddStudentToGroup(
                new Student
                {
                    IndividualPrice = 100,
                    DateOfBirth = new DateTime(2000, 10, 23),
                    StudentName = "Ivan Ivanov",
                    ImageFileName = "1.jpg"
                }, groups[0].GroupId, false);
            groupManager.AddStudentToGroup(
                new Student
                {
                    IndividualPrice = 100,
                    DateOfBirth = new DateTime(1995, 03, 05),
                    StudentName = "Petr Ivanov",
                    ImageFileName = "2.jpg"
                }, groups[0].GroupId, false);
            groupManager.AddStudentToGroup(
                new Student
                {
                    IndividualPrice = 120,
                    DateOfBirth = new DateTime(2001, 06, 14),
                    StudentName = "Ivan Sidorov",
                    ImageFileName = "3.jpg"
                }, groups[1].GroupId, false);
            groupManager.AddStudentToGroup(
                new Student
                {
                    IndividualPrice = 150,
                    DateOfBirth = new DateTime(1999, 12, 06),
                    StudentName = "Maksim Zverev",
                    ImageFileName = "4.jpg"
                }, groups[1].GroupId, false);
            groupManager.AddStudentToGroup(
                new Student
                {
                    IndividualPrice = 150,
                    DateOfBirth = new DateTime(1998, 09, 11),
                    StudentName = "Alex Petrov",
                    ImageFileName = "5.jpg"
                }, groups[0].GroupId, false);
        }
    }
}
