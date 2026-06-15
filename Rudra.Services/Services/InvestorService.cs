using System.Collections.Generic;
using Rudra.Core.Models;
using Rudra.Repository.Repositories;

namespace Rudra.Services.Services
{
    public class InvestorService : IInvestorService
    {
        private readonly IInvestorRepository _repo;

        public InvestorService(IInvestorRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<Investor> GetAll() => _repo.GetAll();

        public Investor? GetById(int id) => _repo.GetById(id);

        public void Create(Investor investor) => _repo.Add(investor);

        public void Update(Investor investor) => _repo.Update(investor);

        public void Delete(int id) => _repo.Delete(id);
    }
}
