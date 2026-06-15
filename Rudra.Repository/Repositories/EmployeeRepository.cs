using System.Collections.Generic;
using System.Linq;
using Rudra.Core.Models;

namespace Rudra.Repository.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Employee> GetAll() => _context.Employees.ToList();

        public Employee? GetById(int id) => _context.Employees.FirstOrDefault(e => e.EmpId == id);

        public void Add(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
        }

        public void Update(Employee employee)
        {
            _context.Employees.Update(employee);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var e = _context.Employees.FirstOrDefault(x => x.EmpId == id);
            if (e != null)
            {
                _context.Employees.Remove(e);
                _context.SaveChanges();
            }
        }
    }
}
