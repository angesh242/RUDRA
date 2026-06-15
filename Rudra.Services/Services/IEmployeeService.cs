using System.Collections.Generic;
using Rudra.Core.Models;

namespace Rudra.Services.Services
{
    public interface IEmployeeService
    {
        IEnumerable<Employee> GetAll();
        Employee? GetById(int id);
        Employee? GetByUserCredentials(string userid, string pswd);
        void Create(Employee employee);
        void Update(Employee employee);
        void Delete(int id);
    }
}
