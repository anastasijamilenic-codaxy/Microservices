using Devices.Models;

namespace Devices.Repositories
{
    public interface IDeviceRepository
    {
        IEnumerable<Device> GetAll(string ipAddress = null, Vendor? vendor = null);
        Device Get(string hostname);
        Device Add(Device device);
        Device Update(Device device);

        void Delete(string hostname);
        Device GetLeastLoaded();
    }
}
