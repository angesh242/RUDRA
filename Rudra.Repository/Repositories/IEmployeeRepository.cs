using System.Collections.Generic;
using Rudra.Core.Models;

namespace Rudra.Repository.Repositories
{
    public interface IEmployeeRepository
    {
        IEnumerable<Employee> GetAll();
        Employee? GetById(int id);
        Employee? GetByUserCredentials(string userid, string pswd);
        void Add(Employee employee);
        void Update(Employee employee);
        void Delete(int id);
    }
}
