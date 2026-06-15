using System.Collections.Generic;
using Rudra.Core.Models;

namespace Rudra.Repository.Repositories
{
    public interface IInvestorRepository
    {
        IEnumerable<Investor> GetAll();
        Investor? GetById(int id);
        void Add(Investor investor);
        void Update(Investor investor);
        void Delete(int id);
    }
}
