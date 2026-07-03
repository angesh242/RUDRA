using System.Collections.Generic;
using Rudra.Core.Models;
using RUDRA.Core.Models;

namespace Rudra.Services.Services
{
    public interface IGrahakService
    {
        IEnumerable<Grahak> GetAll();
        Grahak? GetById(int id);
        void Create(Grahak g);
        void Update(Grahak g);
        void Delete(int id);
    }
}
