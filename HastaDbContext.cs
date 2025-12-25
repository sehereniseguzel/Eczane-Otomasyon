using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace Eczane_Otomasyon
{
    internal class HastaDbContext : DbContext
    {
        public HastaDbContext() : base("name =  HastaDbContext")
        {

        }
        public DbSet<Ilac> Ilacs { get; set; }
        public DbSet<Hasta> Hastas { get; set; }

        public DbSet<Satıs> Satıss { get; set; }

        public DbSet<IlacHasta> IlacHastas { get; set; }
    }
}
