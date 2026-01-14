using Devices.Models;
using Microsoft.EntityFrameworkCore;

namespace Devices.Data
{
    public class DevicesDbContext : DbContext
    {
        public DevicesDbContext(DbContextOptions<DevicesDbContext> options)
            : base(options)
        {
        }

        public DbSet<Device> Devices { get; set; } = null!;
    }
}
