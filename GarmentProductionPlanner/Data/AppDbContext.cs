using Microsoft.EntityFrameworkCore;
using GarmentProductionPlanner.Models;

namespace GarmentProductionPlanner.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<ProductionOrder> ProductionOrders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductionOrder>()
                .HasIndex(p => p.OrderNumber)
                .IsUnique();
        }
    }
}
