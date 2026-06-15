using RUDRA.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using Rudra.Core.Models;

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
        public DbSet<City> Citie  { get; set; }
        public DbSet<Country> Country { get; set; }
        public DbSet<Investor> Investor { get; set; }
        public DbSet<Money> Money { get; set; }
        public DbSet<Money_History> Money_History { get; set; }
        public DbSet<Role> Role { get; set; }
        public DbSet<State> State { get; set; }


    }
}
