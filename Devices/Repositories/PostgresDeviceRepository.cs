using Devices.Models;
using Devices.Data;
using Microsoft.EntityFrameworkCore;

namespace Devices.Repositories
{
    public class PostgresDeviceRepository : IDeviceRepository
    {
        private readonly DevicesDbContext _context;

        public PostgresDeviceRepository(DevicesDbContext context)
        {
            _context = context;
        }

        public Device Add(Device device)
        {
            if (_context.Devices.Any(d => d.Hostname == device.Hostname))
                throw new InvalidOperationException("Hostname must be unique.");

            if (_context.Devices.Any(d => d.Mac == device.Mac))
                throw new InvalidOperationException("MAC address must be unique.");

            _context.Devices.Add(device);
            _context.SaveChanges();
            return device;
        }

        public void Delete(string hostname)
        {
            var device = _context.Devices.SingleOrDefault(d => d.Hostname == hostname);
            if (device == null)
                throw new InvalidOperationException("Device not found");

            _context.Devices.Remove(device);
            _context.SaveChanges();
        }

        public Device Get(string hostname)
        {
            var device = _context.Devices.SingleOrDefault(d => d.Hostname == hostname);
            if (device == null)
                throw new InvalidOperationException($"Device with hostname {hostname} not found.");

            return device;
        }

        public IEnumerable<Device> GetAll(string? ipAddress = null, Vendor? vendor = null)
        {
            return _context.Devices
                .Where(d => (ipAddress == null || d.IpAddress == ipAddress) &&
                            (vendor == null || d.Vendor == vendor))
                .ToList();
        }

        public Device GetLeastLoaded()
        {
            var devices = _context.Devices.ToList();
            if (!devices.Any())
                throw new InvalidOperationException("No devices available.");

            var random = new Random();
            return devices[random.Next(devices.Count)];
        }

        public Device Update(Device device)
        {
            var existing = _context.Devices.SingleOrDefault(d => d.Hostname == device.Hostname);
            if (existing == null) throw new InvalidOperationException("Device not found");

            if (!string.IsNullOrEmpty(device.IpAddress))
                existing.IpAddress = device.IpAddress;

            if (!string.IsNullOrEmpty(device.Model))
                existing.Model = device.Model;

            if (device.Type != default)
                existing.Type = device.Type;

            if (device.Vendor != default)
                existing.Vendor = device.Vendor;

            _context.SaveChanges();
            return existing;
        }
    }
}
