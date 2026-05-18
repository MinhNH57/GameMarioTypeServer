using ModularLLaptop.Data;
using ModularLLaptop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModularLLaptop.Service
{
    public class LaptopService : ILaptopService
    {
        private readonly LaptopDbContext _context;

        public LaptopService(LaptopDbContext context)
        {
            _context = context;
        }

        public IEnumerable<CatalogLaptop> GetAll()
        {
            // Lấy toàn bộ dữ liệu từ DB
            return _context.CatalogLaptop.ToList();
        }

        public CatalogLaptop? GetById(Guid id)
        {
            return _context.CatalogLaptop.FirstOrDefault(l => l.Id == id);
        }

        public void Add(CatalogLaptop laptop)
        {
            _context.CatalogLaptop.Add(laptop);
            _context.SaveChanges();
        }

        public void Delete(Guid id)
        {
            var laptop = _context.CatalogLaptop.Find(id);
            if (laptop != null)
            {
                _context.CatalogLaptop.Remove(laptop);
                _context.SaveChanges();
            }
        }
    }
}
