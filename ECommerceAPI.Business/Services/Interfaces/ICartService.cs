using ECommerceAPI.Common.DTOs.Cart;
using ECommerceAPI.Common.Helpers;

namespace ECommerceAPI.Business.Services.Interfaces
{
    public interface ICartService
    {
        Task<Result<CartDto>> GetCartAsync(string userId);
        Task<Result<CartDto>> AddToCartAsync(string userId, AddToCartDto dto);
        Task<Result<CartDto>> UpdateCartItemAsync(string userId, UpdateCartItemDto dto);
        Task<Result<bool>> RemoveFromCartAsync(string userId, int productId);
    }
}
