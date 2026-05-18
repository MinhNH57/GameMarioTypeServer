using ModularProduct.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModularProduct.Service
{
    public class ProductService
    {
        private readonly List<CatalogProduct> _products = new()
        {
        new CatalogProduct { Id = Guid.NewGuid(), Name = "Laptop" },
        new CatalogProduct { Id = Guid.NewGuid(), Name = "Phone" }
        };

        public IEnumerable<CatalogProduct> GetAll() => _products;
    }
}
