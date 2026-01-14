using Microsoft.EntityFrameworkCore;
using Users.Models;
using System.Collections.Generic;
using System.Reflection.Emit;


namespace Users.Data
{
    public class UsersDbContext : DbContext
    {
        public UsersDbContext(DbContextOptions<UsersDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Username); 
                entity.Property(u => u.PasswordHash).IsRequired();
                entity.Property(u => u.Status).IsRequired();
            });
                }


}
}
