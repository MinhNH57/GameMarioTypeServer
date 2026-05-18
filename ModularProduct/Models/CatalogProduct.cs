using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModularProduct.Models
{
    public class CatalogProduct
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string? Name { get; set; }
        public float? Price { get; set; } = 0f;
    }
}
