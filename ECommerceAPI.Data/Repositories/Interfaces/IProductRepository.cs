using ECommerceAPI.Data.Entities;

namespace ECommerceAPI.Data.Repositories.Interfaces
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<IEnumerable<Product>> GetProductsFilteredAsync(
            int? categoryId,
            string? name,
            int pageNumber,
            int pageSize);

        Task<int> GetFilteredCountAsync(int? categoryId, string? name);
        Task<Product?> GetProductWithCategoryAsync(int id);
    }
}
