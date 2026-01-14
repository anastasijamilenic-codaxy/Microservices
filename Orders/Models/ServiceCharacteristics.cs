using System.ComponentModel.DataAnnotations;

namespace Orders.Models
{
    public class ServiceCharacteristics
    {
        [Required]
        public string Name { get; set; } 
        public int BandwidthUp { get; set; }
        public int BandwidthDown { get; set; }
    }
}
