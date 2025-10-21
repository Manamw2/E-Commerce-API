using e_commerce_API.Models;

namespace e_commerce_API.Repositories.Interfaces
{
    public interface IOrderRepository : IRepository<Order>
    {
        Task<OrderStatus?> UpdateOrderStatusAsync(int orderId);
    }
}

