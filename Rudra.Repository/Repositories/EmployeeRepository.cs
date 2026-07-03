using Microsoft.EntityFrameworkCore;
using Rudra.Core.Models;
using RUDRA.Models.DBContext;

namespace Rudra.Repository.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDBContext _context;

        public EmployeeRepository(ApplicationDBContext context)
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

        public Employee? GetByUserCredentials(string userid, string pswd)
        {
            if (string.IsNullOrWhiteSpace(userid) || string.IsNullOrWhiteSpace(pswd))
                return null;

            // normalize user input to avoid mismatches caused by surrounding spaces or casing
            var userNorm = userid.Trim().ToLower();
            var passNorm = pswd.Trim();

            // trimmed parameters to pass to SQL
            var userParam = userid.Trim();
            var passParam = pswd.Trim();

            // Use LINQ so EF Core projects all mapped properties (including RoleId) automatically.
            // Keep the same normalization: compare UserId case-insensitively and Pswd exactly.
            var emp = _context.Employees
                .AsNoTracking()
                .FirstOrDefault(e => e.UserId != null
                                     && e.UserId.Trim().ToLower() == userNorm
                                     && e.Pswd != null
                                     && e.Pswd == passNorm);

            return emp;
        }
    }
}
