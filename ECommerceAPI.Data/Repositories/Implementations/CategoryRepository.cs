using ECommerceAPI.Data.Context;
using ECommerceAPI.Data.Entities;
using ECommerceAPI.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Data.Repositories.Implementations
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null)
        {
            return await _dbSet.AnyAsync(c =>
                c.Name.ToLower() == name.ToLower() &&
                (!excludeId.HasValue || c.Id != excludeId.Value));
        }
    }
}
