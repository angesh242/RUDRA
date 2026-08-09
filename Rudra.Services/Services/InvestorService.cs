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

        public IEnumerable<Investors> GetAll() => _repo.GetAll();

        public Investors? GetById(int id) => _repo.GetById(id);

        public void Create(Investors investor) => _repo.Add(investor);

        public void Update(Investors investor) => _repo.Update(investor);

        public void Delete(int id) => _repo.Delete(id);
    }
}
