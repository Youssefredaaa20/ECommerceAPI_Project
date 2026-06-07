using ECommerceAPI.Business.Services.Interfaces;
using ECommerceAPI.Common.DTOs.Cart;
using ECommerceAPI.Common.Helpers;
using ECommerceAPI.Data.Entities;
using ECommerceAPI.Data.UnitOfWork;

namespace ECommerceAPI.Business.Services.Implementations
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<CartDto>> GetCartAsync(string userId)
        {
            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);

            if (cart == null)
            {
                return Result<CartDto>.Success(new CartDto
                {
                    Id = 0,
                    Items = new List<CartItemDto>()
                }, "Cart is empty.");
            }

            return Result<CartDto>.Success(MapToCartDto(cart));
        }

        public async Task<Result<CartDto>> AddToCartAsync(string userId, AddToCartDto dto)
        {
            // Validate product exists
            var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);
            if (product == null)
                return Result<CartDto>.NotFound("Product not found.");

            if (product.Count < dto.Quantity)
                return Result<CartDto>.Failure("Insufficient stock available.");

            // Get or create cart
            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
            if (cart == null)
            {
                cart = new Cart { UserId = userId, Items = new List<CartItem>() };
                await _unitOfWork.Carts.AddAsync(cart);
                await _unitOfWork.SaveChangesAsync();

                // Reload with items
                cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
            }

            // Check if product already in cart
            var existingItem = cart!.Items.FirstOrDefault(ci => ci.ProductId == dto.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity += dto.Quantity;
                if (existingItem.Quantity > product.Count)
                    return Result<CartDto>.Failure("Insufficient stock available.");
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    CartId = cart.Id,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity
                });
            }

            await _unitOfWork.SaveChangesAsync();

            // Reload cart with items and products
            cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
            return Result<CartDto>.Success(MapToCartDto(cart!), "Item added to cart.");
        }

        public async Task<Result<CartDto>> UpdateCartItemAsync(string userId, UpdateCartItemDto dto)
        {
            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
            if (cart == null)
                return Result<CartDto>.NotFound("Cart not found.");

            var cartItem = cart.Items.FirstOrDefault(ci => ci.ProductId == dto.ProductId);
            if (cartItem == null)
                return Result<CartDto>.NotFound("Product not found in cart.");

            var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);
            if (product != null && dto.Quantity > product.Count)
                return Result<CartDto>.Failure("Insufficient stock available.");

            if (dto.Quantity <= 0)
            {
                cart.Items.Remove(cartItem);
            }
            else
            {
                cartItem.Quantity = dto.Quantity;
            }

            await _unitOfWork.SaveChangesAsync();

            cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
            return Result<CartDto>.Success(MapToCartDto(cart!), "Cart updated successfully.");
        }

        public async Task<Result<bool>> RemoveFromCartAsync(string userId, int productId)
        {
            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
            if (cart == null)
                return Result<bool>.NotFound("Cart not found.");

            var cartItem = cart.Items.FirstOrDefault(ci => ci.ProductId == productId);
            if (cartItem == null)
                return Result<bool>.NotFound("Product not found in cart.");

            cart.Items.Remove(cartItem);
            await _unitOfWork.SaveChangesAsync();

            return Result<bool>.Success(true, "Item removed from cart.");
        }

        private static CartDto MapToCartDto(Cart cart)
        {
            return new CartDto
            {
                Id = cart.Id,
                Items = cart.Items.Select(ci => new CartItemDto
                {
                    ProductId = ci.ProductId,
                    ProductTitle = ci.Product.Title,
                    UnitPrice = ci.Product.Price,
                    Quantity = ci.Quantity,
                    ImageUrl = ci.Product.ImageUrl
                }).ToList()
            };
        }
    }
}
