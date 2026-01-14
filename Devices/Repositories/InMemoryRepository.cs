using Devices.Models;
using System.Xml.Linq;

namespace Devices.Repositories
{
    public class InMemoryRepository : IDeviceRepository
    {
        private readonly List<Device> _devices = new();

        public Device Add(Device device)
        {
            if (_devices.Any(d => d.Hostname == device.Hostname))
                throw new InvalidOperationException("Hostname must be unique.");

            if (_devices.Any(d => d.Mac == device.Mac))
                throw new InvalidOperationException("MAC address must be unique.");

            _devices.Add(device);
            return device;
        }

        public void Delete(string hostname)
        {
            var device = _devices.SingleOrDefault(d => d.Hostname == hostname);
            if (device == null)
                throw new InvalidOperationException("Device not found");

            _devices.Remove(device);
        }

        public Device Get(string hostname)
        {
            var device = _devices.SingleOrDefault(d => d.Hostname == hostname);
            if (device == null)
            {
                throw new InvalidOperationException($"Device with hostname {hostname} not found.");
            }

            return device;
        }

        public IEnumerable<Device> GetAll(string? ipAddress = null, Vendor? vendor = null)
        {
            return _devices.Where(d =>
               (ipAddress == null || d.IpAddress == ipAddress) &&
               (vendor == null || d.Vendor == vendor));
        }

        public Device GetLeastLoaded()
        {
            if (_devices.Count == 0)
                throw new InvalidOperationException("No devices available.");

            var random = new Random();
            return _devices[random.Next(_devices.Count)];
        }

        public Device Update(Device device)
        {
            var existing = _devices.SingleOrDefault(d => d.Hostname == device.Hostname);
            if (existing == null) throw new InvalidOperationException("Device not found");

            if (!string.IsNullOrEmpty(device.IpAddress))
                existing.IpAddress = device.IpAddress;

            if (!string.IsNullOrEmpty(device.Model))
                existing.Model = device.Model;

            if (device.Type != default)
                existing.Type = device.Type;

            if (device.Vendor != default)
                existing.Vendor = device.Vendor;

            return existing;


        }
    }
}
