using ECommerceAPI.Common.DTOs.Order;
using ECommerceAPI.Common.Helpers;

namespace ECommerceAPI.Business.Services.Interfaces
{
    public interface IOrderService
    {
        Task<Result<OrderDetailsDto>> PlaceOrderAsync(string userId);
        Task<Result<IEnumerable<OrderDto>>> GetOrdersHistoryAsync(string userId);
        Task<Result<OrderDetailsDto>> GetOrderDetailsAsync(int orderId, string userId);
    }
}
