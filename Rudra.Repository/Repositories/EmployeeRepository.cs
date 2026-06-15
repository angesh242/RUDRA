using System.Collections.Generic;
using System.Linq;
using Rudra.Core.Models;
using Microsoft.EntityFrameworkCore;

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

            var emp = _context.Employees
                .FromSqlInterpolated($@"SELECT EmpId, Name, Age, Mobile, Address, AdharCard,
                                          CAST([UserId] AS nvarchar(50)) AS [UserId],
                                          CAST([Pswd] AS nvarchar(50)) AS [Pswd]
                                   FROM [Employee]
                                   WHERE CAST([UserId] AS nvarchar(50)) = {userParam}
                                     AND CAST([Pswd] AS nvarchar(50)) = {passParam}")
                .AsNoTracking()
                .FirstOrDefault();

            if (emp == null)
                return null;

            // Compare user id case-insensitively in memory to match previous behavior
            if (emp.UserId != null && emp.UserId.Trim().ToLower() == userNorm && emp.Pswd != null && emp.Pswd == passNorm)
                return emp;

            return null;
        }
    }
}
