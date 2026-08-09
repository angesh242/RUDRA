using System.Collections.Generic;
using Rudra.Core.Models;

namespace Rudra.Repository.Repositories
{
    public interface IInvestorRepository
    {
        IEnumerable<Investors> GetAll();
        Investors? GetById(int id);
        void Add(Investors investor);
        void Update(Investors investor);
        void Delete(int id);
    }
}
