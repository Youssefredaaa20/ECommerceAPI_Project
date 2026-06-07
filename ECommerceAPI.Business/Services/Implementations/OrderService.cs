using ECommerceAPI.Business.Services.Interfaces;
using ECommerceAPI.Common.DTOs.Order;
using ECommerceAPI.Common.Helpers;
using ECommerceAPI.Data.Entities;
using ECommerceAPI.Data.UnitOfWork;

namespace ECommerceAPI.Business.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<OrderDetailsDto>> PlaceOrderAsync(string userId)
        {
            // Get user's cart
            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
            if (cart == null || !cart.Items.Any())
                return Result<OrderDetailsDto>.Failure("Cart is empty. Add items before placing an order.");

            // Validate stock for all items
            foreach (var item in cart.Items)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                if (product == null)
                    return Result<OrderDetailsDto>.Failure($"Product '{item.Product.Title}' is no longer available.");
                if (product.Count < item.Quantity)
                    return Result<OrderDetailsDto>.Failure($"Insufficient stock for '{product.Title}'. Available: {product.Count}.");
            }

            // Create order
            var order = new Order
            {
                UserId = userId,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                Items = new List<OrderItem>()
            };

            decimal totalAmount = 0;

            foreach (var cartItem in cart.Items)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(cartItem.ProductId);

                var orderItem = new OrderItem
                {
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity,
                    UnitPrice = product!.Price
                };

                order.Items.Add(orderItem);
                totalAmount += orderItem.UnitPrice * orderItem.Quantity;

                // Decrease stock
                product.Count -= cartItem.Quantity;
                _unitOfWork.Products.Update(product);
            }

            order.TotalAmount = totalAmount;

            await _unitOfWork.Orders.AddAsync(order);

            // Clear the cart
            cart.Items.Clear();

            await _unitOfWork.SaveChangesAsync();

            // Reload order with product details
            var createdOrder = await _unitOfWork.Orders.GetOrderWithItemsAsync(order.Id, userId);

            return Result<OrderDetailsDto>.Created(MapToOrderDetailsDto(createdOrder!), "Order placed successfully.");
        }

        public async Task<Result<IEnumerable<OrderDto>>> GetOrdersHistoryAsync(string userId)
        {
            var orders = await _unitOfWork.Orders.GetOrdersByUserIdAsync(userId);

            var orderDtos = orders.Select(o => new OrderDto
            {
                Id = o.Id,
                CreatedAt = o.CreatedAt,
                TotalAmount = o.TotalAmount,
                Status = o.Status.ToString(),
                ItemCount = o.Items.Count
            });

            return Result<IEnumerable<OrderDto>>.Success(orderDtos);
        }

        public async Task<Result<OrderDetailsDto>> GetOrderDetailsAsync(int orderId, string userId)
        {
            var order = await _unitOfWork.Orders.GetOrderWithItemsAsync(orderId, userId);
            if (order == null)
                return Result<OrderDetailsDto>.NotFound("Order not found.");

            return Result<OrderDetailsDto>.Success(MapToOrderDetailsDto(order));
        }

        private static OrderDetailsDto MapToOrderDetailsDto(Order order)
        {
            return new OrderDetailsDto
            {
                Id = order.Id,
                CreatedAt = order.CreatedAt,
                TotalAmount = order.TotalAmount,
                Status = order.Status.ToString(),
                Items = order.Items.Select(oi => new OrderItemDto
                {
                    ProductId = oi.ProductId,
                    ProductTitle = oi.Product.Title,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice
                }).ToList()
            };
        }
    }
}
