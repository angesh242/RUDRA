using System.Collections.Generic;
using Rudra.Core.Models;
using Rudra.Repository.Repositories;

namespace Rudra.Services.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repo;

        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<Employee> GetAll() => _repo.GetAll();

        public Employee? GetById(int id) => _repo.GetById(id);

        public Employee? GetByUserCredentials(string userid, string pswd) =>
            _repo.GetByUserCredentials(userid, pswd);

        public void Create(Employee employee) => _repo.Add(employee);

        public void Update(Employee employee) => _repo.Update(employee);

        public void Delete(int id) => _repo.Delete(id);
    }
}
