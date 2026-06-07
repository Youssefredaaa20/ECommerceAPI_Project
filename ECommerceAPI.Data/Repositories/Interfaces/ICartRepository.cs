using ECommerceAPI.Data.Entities;

namespace ECommerceAPI.Data.Repositories.Interfaces
{
    public interface ICartRepository : IGenericRepository<Cart>
    {
        Task<Cart?> GetCartByUserIdAsync(string userId);
        Task<Cart?> GetCartWithItemsAsync(string userId);
    }
}
