using System.Collections.Generic;
using Rudra.Core.Models;

namespace Rudra.Services.Services
{
    public interface IInvestorService
    {
        IEnumerable<Investor> GetAll();
        Investor? GetById(int id);
        void Create(Investor investor);
        void Update(Investor investor);
        void Delete(int id);
    }
}
