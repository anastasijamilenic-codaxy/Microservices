using Microsoft.EntityFrameworkCore;
using Orders.Data;
using Orders.Models;

namespace Orders.Repositories
{
    public class PostgresOrderRepository : IOrderRepository
    {
        private readonly OrdersDbContext _context;

        public PostgresOrderRepository(OrdersDbContext context)
        {
            _context = context;
        }

        public Order Cancel(Guid orderId)
        {
            var order = _context.Orders.SingleOrDefault(o => o.OrderId == orderId)
                        ?? throw new InvalidOperationException("Order not found");

            order.State = OrderState.Cancelled;
            _context.SaveChanges();
            return order;
        }

        public Order Create(Order order)
        {
            _context.Orders.Add(order);
            _context.SaveChanges();
            return order;
        }

        public Order? Get(Guid orderId)
        {
            return _context.Orders.SingleOrDefault(o => o.OrderId == orderId);
        }

        public IEnumerable<Order> GetAll(string? customer = null, string? serviceName = null)
        {
            return _context.Orders
                .Where(o => (string.IsNullOrEmpty(customer) || o.Customer == customer) &&
                            (string.IsNullOrEmpty(serviceName) || o.Characteristics.Name == serviceName))
                .ToList();
        }

        public Order Update(Order order)
        {
            _context.Orders.Update(order);  
            _context.SaveChanges();
            return order;
        }
    }
}
