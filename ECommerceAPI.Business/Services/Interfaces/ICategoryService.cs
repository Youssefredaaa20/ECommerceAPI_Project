using ECommerceAPI.Common.DTOs.Category;
using ECommerceAPI.Common.Helpers;

namespace ECommerceAPI.Business.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<Result<IEnumerable<CategoryDto>>> GetAllCategoriesAsync();
        Task<Result<CategoryDto>> GetCategoryByIdAsync(int id);
        Task<Result<CategoryDto>> CreateCategoryAsync(CreateCategoryDto dto);
        Task<Result<CategoryDto>> UpdateCategoryAsync(int id, UpdateCategoryDto dto);
        Task<Result<bool>> DeleteCategoryAsync(int id);
        Task<Result<CategoryDto>> UploadCategoryImageAsync(int id, string imageUrl);
    }
}
