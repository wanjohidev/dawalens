using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using dawalens.Models;
using Microsoft.EntityFrameworkCore;

namespace dawalens.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base (options) { }
     
        public DbSet<CachedDrugLabel> CachedDrugLabels { get; set; }

        // Adding index - faster lookups, prevents duplicate cache entries
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CachedDrugLabel>()
                .HasIndex(x => x.GenericName)
                .IsUnique();
        }
    }
}