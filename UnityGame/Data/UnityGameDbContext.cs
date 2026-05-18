using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityGame.Model;

namespace UnityGame.Data
{
    public class UnityGameDbContext : DbContext
    {
        public UnityGameDbContext(DbContextOptions<UnityGameDbContext> options)
    : base(options)
        {
        }

        public DbSet<GamePlayer> CatalogPlayer { get; set; }
    }
}
