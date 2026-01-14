using System.Collections.Generic;
using Orders.Models;
using Microsoft.EntityFrameworkCore;


namespace Orders.Data
{
    public class OrdersDbContext : DbContext
    {
        public OrdersDbContext(DbContextOptions<OrdersDbContext> options)
            : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(o => o.OrderId); 
                entity.ToTable("Orders");

                entity.OwnsOne(o => o.Characteristics, sa =>
                {
                    sa.Property(p => p.Name).IsRequired();
                    sa.Property(p => p.BandwidthUp);
                    sa.Property(p => p.BandwidthDown);
                    
                    sa.Property(p => p.Name).HasColumnName("ServiceName");
                });
            });
        }

    }
}
