using Microsoft.EntityFrameworkCore;
using Rudra.Core.Models;

namespace Rudra.Repository
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Investor> Investors { get; set; }
        public DbSet<Rudra.Core.Models.Employee> Employees { get; set; }
    }
}
