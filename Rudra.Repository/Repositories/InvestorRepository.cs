using System.Collections.Generic;
using System.Linq;
using Rudra.Core.Models;
using RUDRA.Models.DBContext;

namespace Rudra.Repository.Repositories
{
    public class InvestorRepository : IInvestorRepository
    {
        private readonly ApplicationDBContext _context;

        public InvestorRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public IEnumerable<Investors> GetAll()
        {
            return _context.Investors.ToList();
        }

        public Investors? GetById(int id)
        {
            return _context.Investors.FirstOrDefault(i => i.Id == id);
        }

        public void Add(Investors investor)
        {
            _context.Investors.Add(investor);
            _context.SaveChanges();
        }

        public void Update(Investors investor)
        {
            _context.Investors.Update(investor);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var inv = _context.Investors.FirstOrDefault(i => i.Id == id);
            if (inv != null)
            {
                _context.Investors.Remove(inv);
                _context.SaveChanges();
            }
        }
    }
}
