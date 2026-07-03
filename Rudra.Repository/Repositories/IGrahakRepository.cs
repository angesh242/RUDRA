using System.Collections.Generic;
using Rudra.Core.Models;
using RUDRA.Core.Models;

namespace Rudra.Repository.Repositories
{
    public interface IGrahakRepository
    {
        IEnumerable<Grahak> GetAll();
        Grahak? GetById(int id);
        void Add(Grahak g);
        void Update(Grahak g);
        void Delete(int id);
    }
}
