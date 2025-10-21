using e_commerce_API.Data;
using e_commerce_API.Models;
using e_commerce_API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace e_commerce_API.Repositories
{
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        public OrderRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<OrderStatus?> UpdateOrderStatusAsync(int orderId)
        {
            var order = await GetFirstOrDefaultAsync(
                filter: o => o.Id == orderId,
                includeProperties: "OrderItems.Product"
            );

            if (order == null || order.Status == OrderStatus.Delivered)
            {
                return null;
            }

            // Progress status to next stage
            var newStatus = order.Status switch
            {
                OrderStatus.Pending => OrderStatus.Paid,
                OrderStatus.Paid => OrderStatus.Processing,
                OrderStatus.Processing => OrderStatus.Shipped,
                OrderStatus.Shipped => OrderStatus.Delivered,
                _ => order.Status
            };

            order.Status = newStatus;

            return newStatus;
        }
    }
}

