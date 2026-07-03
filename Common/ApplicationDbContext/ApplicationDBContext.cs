using Microsoft.EntityFrameworkCore;
using Rudra.Core.Models;
using RUDRA.Core.Models;

namespace RUDRA.Models.DBContext
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
           : base(options)
        {
        }

        public DbSet<Account> Account { get; set; }
        public DbSet<Area> Area { get; set; }
        public DbSet<Employee> Employees { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>().ToTable("Employee");
        }
        public DbSet<City> Citie  { get; set; }
        public DbSet<Country> Country { get; set; }
        public DbSet<Investor> Investors { get; set; }
        public DbSet<Money> Money { get; set; }
        public DbSet<Money_History> Money_History { get; set; }
        public DbSet<Role> Role { get; set; }
        public DbSet<State> State { get; set; }
        public DbSet<Grahak> Grahak { get; set; }
        

    }
}

