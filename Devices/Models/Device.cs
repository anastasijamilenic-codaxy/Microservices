using System.ComponentModel.DataAnnotations;

namespace Devices.Models
{
    public class Device
    {
        [Required]
        [RegularExpression(@"^([0-9A-Fa-f]{2}[:-]){5}([0-9A-Fa-f]{2})$", ErrorMessage = "Invalid MAC address")]

        public string Mac { get; set; }
        [Required]
        [Key]
        public string Hostname { get; set; }
        [Required]
        [RegularExpression(@"^(?:[0-9]{1,3}\.){3}[0-9]{1,3}$", ErrorMessage = "Invalid IP address")]

        public string IpAddress { get; set; }
        [Required]
        public DeviceType Type { get; set; }
        [Required]
        public Vendor Vendor { get; set; }
        [Required]
        public string Model { get; set; }
    }
}
