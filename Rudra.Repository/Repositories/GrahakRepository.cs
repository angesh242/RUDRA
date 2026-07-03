using System.Collections.Generic;
using System.Linq;
using Rudra.Core.Models;
using RUDRA.Core.Models;
using RUDRA.Models.DBContext;

namespace Rudra.Repository.Repositories
{
    public class GrahakRepository : IGrahakRepository
    {
        private readonly ApplicationDBContext _context;

        public GrahakRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public IEnumerable<Grahak> GetAll() => _context.Grahak.ToList();

        public Grahak? GetById(int id) => _context.Grahak.FirstOrDefault(g => g.Gid == id);

        public void Add(Grahak g)
        {
            _context.Grahak.Add(g);
            _context.SaveChanges();
        }

        public void Update(Grahak g)
        {
            _context.Grahak.Update(g);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var g = _context.Grahak.FirstOrDefault(x => x.Gid == id);
            if (g != null)
            {
                _context.Grahak.Remove(g);
                _context.SaveChanges();
            }
        }
    }
}
