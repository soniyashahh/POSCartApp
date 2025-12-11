using POSCartApp.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace POSCartApp.Repositories
{
    public class InMemoryOrderRepository : IOrderRepository
    {
        private readonly List<Order> _orders = new();

        public Task<List<Order>> GetAllAsync()
        {
            return Task.FromResult(_orders.Select(o => o).ToList());
        }

        public Task<Order?> GetByIdAsync(int id)
        {
            var o = _orders.FirstOrDefault(x => x.Id == id);
            return Task.FromResult(o);
        }

        public Task AddAsync(Order order)
        {
            var nextId = _orders.Any() ? _orders.Max(o => o.Id) + 1 : 1;
            order.Id = nextId;
            // ensure Items collection is not null
            order.Items ??= new List<OrderItem>();
            // copy items to prevent external mutation
            var itemsCopy = order.Items.Select(i => new OrderItem
            {
                Id = i.Id,
                OrderId = order.Id,
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                Subtotal = i.Subtotal
            }).ToList();

            order.Items = itemsCopy;
            _orders.Add(order);
            return Task.CompletedTask;
        }
    }
}
