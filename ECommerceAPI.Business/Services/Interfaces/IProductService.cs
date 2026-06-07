using ECommerceAPI.Common.DTOs.Product;
using ECommerceAPI.Common.Helpers;

namespace ECommerceAPI.Business.Services.Interfaces
{
    public interface IProductService
    {
        Task<Result<PaginatedResult<ProductDto>>> GetProductsAsync(ProductQueryParameters parameters);
        Task<Result<ProductDto>> GetProductByIdAsync(int id);
        Task<Result<ProductDto>> CreateProductAsync(CreateProductDto dto);
        Task<Result<ProductDto>> UpdateProductAsync(int id, UpdateProductDto dto);
        Task<Result<bool>> DeleteProductAsync(int id);
        Task<Result<ProductDto>> UploadProductImageAsync(int id, string imageUrl);
    }
}
