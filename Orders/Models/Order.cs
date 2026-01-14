using System.ComponentModel.DataAnnotations;

namespace Orders.Models
{
    public class Order
    {
        [Key]
        public Guid OrderId { get; set; } = Guid.NewGuid();
        public string Customer { get; set; } 
        public string Hostname { get; set; } 
        public OrderState State { get; set; } = OrderState.Acknowledged;
        public DateTime Created { get; set; } = DateTime.UtcNow;
        public Guid? WorkflowId { get; set; }
        public ServiceCharacteristics Characteristics { get; set; } = new();
    }
}
