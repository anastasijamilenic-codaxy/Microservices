using Orders.Models;

namespace Orders.Repositories
{
    public class InMemoryOrderRepository
    {
        private readonly List<Order> _orders = new();

        public Order Cancel(Guid orderId)
        {
            var order = Get(orderId) ?? throw new InvalidOperationException("Order not found");
            order.State = OrderState.Cancelled;
            return order;
        }

        public Order Create(Order order)
        {
            _orders.Add(order);
            return order;
        }

        public Order? Get(Guid orderId) => _orders.SingleOrDefault(o => o.OrderId == orderId);

        public IEnumerable<Order> GetAll(string? customer = null, string? serviceName = null)
        {
            return _orders.Where(o =>
            (string.IsNullOrEmpty(customer) || o.Customer == customer) &&
            (string.IsNullOrEmpty(serviceName) || o.Characteristics.Name == serviceName)
            );
        }
    }
}
