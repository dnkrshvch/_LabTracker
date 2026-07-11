using Microsoft.Extensions.Configuration;
using System.IO;
using VT9ArchitectureBusiness.Managers;
using VT9ArchitectureDomain.Interfaces;
using VT9ArchitectureDALL.Repositories;

namespace VT9ArchitectureBusiness.Infastructure
{
    public class ManagerFactory
    {
        private readonly IUnitOfWork unitOfWork;
        private StudentManager studentManager;
        private GroupManager groupManager;

        public ManagerFactory(string connStringName)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();
            var connString = configuration.GetConnectionString(connStringName);
            unitOfWork = new EfUnitOfWork(connString);
        }

        public StudentManager GetStudentManager()
        {   
            return studentManager ??= new StudentManager(unitOfWork);
        }

        public GroupManager GetGroupManager()
        {
            return groupManager ??= new GroupManager(unitOfWork);
        }
    }
}
