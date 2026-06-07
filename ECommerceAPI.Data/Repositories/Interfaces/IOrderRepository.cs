using ECommerceAPI.Data.Entities;

namespace ECommerceAPI.Data.Repositories.Interfaces
{
    public interface IOrderRepository : IGenericRepository<Order>
    {
        Task<IEnumerable<Order>> GetOrdersByUserIdAsync(string userId);
        Task<Order?> GetOrderWithItemsAsync(int orderId, string userId);
    }
}
