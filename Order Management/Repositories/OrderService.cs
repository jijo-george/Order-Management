using Microsoft.EntityFrameworkCore;
using Order_Management.Data;
using Order_Management.Data.ApplicationDbContext;
using Order_Management.Models;
using Order_Management.Repositories.IRepositories;

namespace Order_Management.Repositories
{
    public class OrderService : IOrderService
    {
        private readonly appDbContext _context;

        public OrderService(appDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Create(OrderCreateModel model)
        {
            try
            {
                var order = new Order
                {
                    CustomerId = model.CustomerId,
                    OrderDate = DateTime.UtcNow,
                    OrderItems = model.Items.Select(x => new OrderItem
                    {
                        ProductId = x.ProductId,
                        Quantity = x.Quantity
                    }).ToList()
                };

                await _context.Order.AddAsync(order);
                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<OrderModel>> GetAll()
        {
            var orders = await _context.Order
                .Include(x => x.OrderItems)
                .ToListAsync();

            return orders.Select(o => new OrderModel
            {
                OrderId = o.OrderId,
                CustomerId = o.CustomerId,
                OrderDate = o.OrderDate
            }).ToList();
        }

        public async Task<List<OrderModel>> GetCustomerOrders(int customerId)
        {
            var orders = await _context.Order
                .Where(x => x.CustomerId == customerId)
                .Include(x => x.OrderItems)
                .ToListAsync();

            return orders.Select(o => new OrderModel
            {
                OrderId = o.OrderId,
                CustomerId = o.CustomerId,
                OrderDate = o.OrderDate
            }).ToList();
        }
    }
}
