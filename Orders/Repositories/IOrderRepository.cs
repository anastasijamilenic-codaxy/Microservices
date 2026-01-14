using Orders.Models;

namespace Orders.Repositories
{
    public interface IOrderRepository
    {
        IEnumerable<Order> GetAll(string? customer = null, string? serviceName = null);
        Order? Get(Guid orderId);
        Order Create(Order order);
        Order Cancel(Guid orderId);

        public Order Update(Order order);
    }
}
