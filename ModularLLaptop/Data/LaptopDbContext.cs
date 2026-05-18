using Microsoft.EntityFrameworkCore;
using ModularLLaptop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModularLLaptop.Data
{
    public class LaptopDbContext : DbContext
    {
        public LaptopDbContext(DbContextOptions<LaptopDbContext> options)
            : base(options)
        {
        }

        public DbSet<CatalogLaptop> CatalogLaptop { get; set; }
    }
}
