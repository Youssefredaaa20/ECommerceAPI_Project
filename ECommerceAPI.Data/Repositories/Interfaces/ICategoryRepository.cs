using ECommerceAPI.Data.Entities;

namespace ECommerceAPI.Data.Repositories.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
    }
}
