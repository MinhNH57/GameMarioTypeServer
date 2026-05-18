using ModularLLaptop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModularLLaptop.Service
{
    public interface ILaptopService
    {
        IEnumerable<CatalogLaptop> GetAll();
        CatalogLaptop? GetById(Guid id);
        void Add(CatalogLaptop laptop);
        void Delete(Guid id);
    }
}
