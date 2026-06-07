using ECommerceAPI.Business.Services.Interfaces;
using ECommerceAPI.Common.DTOs.Product;
using ECommerceAPI.Common.Helpers;
using ECommerceAPI.Data.Entities;
using ECommerceAPI.Data.UnitOfWork;

namespace ECommerceAPI.Business.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<PaginatedResult<ProductDto>>> GetProductsAsync(ProductQueryParameters parameters)
        {
            var products = await _unitOfWork.Products.GetProductsFilteredAsync(
                parameters.CategoryId,
                parameters.Name,
                parameters.PageNumber,
                parameters.PageSize);

            var totalCount = await _unitOfWork.Products.GetFilteredCountAsync(
                parameters.CategoryId,
                parameters.Name);

            var productDtos = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                Price = p.Price,
                Count = p.Count,
                ImageUrl = p.ImageUrl,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name
            }).ToList();

            var paginatedResult = new PaginatedResult<ProductDto>
            {
                Items = productDtos,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize,
                TotalCount = totalCount
            };

            return Result<PaginatedResult<ProductDto>>.Success(paginatedResult);
        }

        public async Task<Result<ProductDto>> GetProductByIdAsync(int id)
        {
            var product = await _unitOfWork.Products.GetProductWithCategoryAsync(id);
            if (product == null)
                return Result<ProductDto>.NotFound("Product not found.");

            return Result<ProductDto>.Success(new ProductDto
            {
                Id = product.Id,
                Title = product.Title,
                Description = product.Description,
                Price = product.Price,
                Count = product.Count,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                CategoryName = product.Category.Name
            });
        }

        public async Task<Result<ProductDto>> CreateProductAsync(CreateProductDto dto)
        {
            // Validate category exists
            var category = await _unitOfWork.Categories.GetByIdAsync(dto.CategoryId);
            if (category == null)
                return Result<ProductDto>.Failure("Category not found.");

            var product = new Product
            {
                Title = dto.Title,
                Description = dto.Description,
                Price = dto.Price,
                Count = dto.Count,
                CategoryId = dto.CategoryId
            };

            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            return Result<ProductDto>.Created(new ProductDto
            {
                Id = product.Id,
                Title = product.Title,
                Description = product.Description,
                Price = product.Price,
                Count = product.Count,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                CategoryName = category.Name
            }, "Product created successfully.");
        }

        public async Task<Result<ProductDto>> UpdateProductAsync(int id, UpdateProductDto dto)
        {
            var product = await _unitOfWork.Products.GetProductWithCategoryAsync(id);
            if (product == null)
                return Result<ProductDto>.NotFound("Product not found.");

            var category = await _unitOfWork.Categories.GetByIdAsync(dto.CategoryId);
            if (category == null)
                return Result<ProductDto>.Failure("Category not found.");

            product.Title = dto.Title;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Count = dto.Count;
            product.CategoryId = dto.CategoryId;

            _unitOfWork.Products.Update(product);
            await _unitOfWork.SaveChangesAsync();

            return Result<ProductDto>.Success(new ProductDto
            {
                Id = product.Id,
                Title = product.Title,
                Description = product.Description,
                Price = product.Price,
                Count = product.Count,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                CategoryName = category.Name
            }, "Product updated successfully.");
        }

        public async Task<Result<bool>> DeleteProductAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
                return Result<bool>.NotFound("Product not found.");

            _unitOfWork.Products.Delete(product);
            await _unitOfWork.SaveChangesAsync();

            return Result<bool>.Success(true, "Product deleted successfully.");
        }

        public async Task<Result<ProductDto>> UploadProductImageAsync(int id, string imageUrl)
        {
            var product = await _unitOfWork.Products.GetProductWithCategoryAsync(id);
            if (product == null)
                return Result<ProductDto>.NotFound("Product not found.");

            product.ImageUrl = imageUrl;
            _unitOfWork.Products.Update(product);
            await _unitOfWork.SaveChangesAsync();

            return Result<ProductDto>.Success(new ProductDto
            {
                Id = product.Id,
                Title = product.Title,
                Description = product.Description,
                Price = product.Price,
                Count = product.Count,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                CategoryName = product.Category.Name
            }, "Product image uploaded successfully.");
        }
    }
}
