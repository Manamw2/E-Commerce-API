using e_commerce_API.Data;
using e_commerce_API.Models;
using e_commerce_API.Repositories.Interfaces;

namespace e_commerce_API.Repositories
{
    public class OrderItemRepository : Repository<OrderItem>, IOrderItemRepository
    {
        public OrderItemRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}

