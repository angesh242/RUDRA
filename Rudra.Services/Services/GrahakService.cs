using System.Collections.Generic;
using Rudra.Core.Models;
using Rudra.Repository.Repositories;
using RUDRA.Core.Models;

namespace Rudra.Services.Services
{
    public class GrahakService : IGrahakService
    {
        private readonly IGrahakRepository _repo;

        public GrahakService(IGrahakRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<Grahak> GetAll() => _repo.GetAll();

        public Grahak? GetById(int id) => _repo.GetById(id);

        public void Create(Grahak g) => _repo.Add(g);

        public void Update(Grahak g) => _repo.Update(g);

        public void Delete(int id) => _repo.Delete(id);
    }
}
