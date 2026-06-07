using ECommerceAPI.Business.Services.Interfaces;
using ECommerceAPI.Common.DTOs.Category;
using ECommerceAPI.Common.Helpers;
using ECommerceAPI.Data.Entities;
using ECommerceAPI.Data.UnitOfWork;

namespace ECommerceAPI.Business.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<IEnumerable<CategoryDto>>> GetAllCategoriesAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();

            var categoryDtos = categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                ImageUrl = c.ImageUrl
            });

            return Result<IEnumerable<CategoryDto>>.Success(categoryDtos);
        }

        public async Task<Result<CategoryDto>> GetCategoryByIdAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null)
                return Result<CategoryDto>.NotFound("Category not found.");

            return Result<CategoryDto>.Success(new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                ImageUrl = category.ImageUrl
            });
        }

        public async Task<Result<CategoryDto>> CreateCategoryAsync(CreateCategoryDto dto)
        {
            var exists = await _unitOfWork.Categories.ExistsByNameAsync(dto.Name);
            if (exists)
                return Result<CategoryDto>.Failure("A category with this name already exists.");

            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description
            };

            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.SaveChangesAsync();

            return Result<CategoryDto>.Created(new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                ImageUrl = category.ImageUrl
            }, "Category created successfully.");
        }

        public async Task<Result<CategoryDto>> UpdateCategoryAsync(int id, UpdateCategoryDto dto)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null)
                return Result<CategoryDto>.NotFound("Category not found.");

            var exists = await _unitOfWork.Categories.ExistsByNameAsync(dto.Name, id);
            if (exists)
                return Result<CategoryDto>.Failure("A category with this name already exists.");

            category.Name = dto.Name;
            category.Description = dto.Description;

            _unitOfWork.Categories.Update(category);
            await _unitOfWork.SaveChangesAsync();

            return Result<CategoryDto>.Success(new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                ImageUrl = category.ImageUrl
            }, "Category updated successfully.");
        }

        public async Task<Result<bool>> DeleteCategoryAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null)
                return Result<bool>.NotFound("Category not found.");

            // Check if category has products
            var productsCount = await _unitOfWork.Products.CountAsync(p => p.CategoryId == id);
            if (productsCount > 0)
                return Result<bool>.Failure("Cannot delete category that has products.");

            _unitOfWork.Categories.Delete(category);
            await _unitOfWork.SaveChangesAsync();

            return Result<bool>.Success(true, "Category deleted successfully.");
        }

        public async Task<Result<CategoryDto>> UploadCategoryImageAsync(int id, string imageUrl)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null)
                return Result<CategoryDto>.NotFound("Category not found.");

            category.ImageUrl = imageUrl;
            _unitOfWork.Categories.Update(category);
            await _unitOfWork.SaveChangesAsync();

            return Result<CategoryDto>.Success(new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                ImageUrl = category.ImageUrl
            }, "Category image uploaded successfully.");
        }
    }
}
