using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace Eczane_Otomasyon
{
    internal class IlacDbContext:DbContext
    {
        public IlacDbContext() : base("name =  IlacDbContext")
        {
        }

        public DbSet<Ilac> Ilacs { get; set; }
        public DbSet<Hasta> Hastas { get; set; }

        public DbSet<Satıs> Satıss { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Satıs>()
                .HasRequired(h => h.Hasta)
                .WithMany()
                .HasForeignKey(h => h.hasta_id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Satıs>()
                .HasRequired(h => h.Ilac)
                .WithMany(i => i.Satıss)
                .HasForeignKey(h => h.ilac_id)
                .WillCascadeOnDelete(false);
        }
    }
}
