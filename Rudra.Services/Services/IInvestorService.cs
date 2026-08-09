using System.Collections.Generic;
using Rudra.Core.Models;

namespace Rudra.Services.Services
{
    public interface IInvestorService
    {
        IEnumerable<Investors> GetAll();
        Investors? GetById(int id);
        void Create(Investors investor);
        void Update(Investors investor);
        void Delete(int id);
    }
}
