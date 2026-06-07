using ECommerceAPI.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.API.Controllers
{
    [Authorize(Policy = "RequireAdminRole")]
    public class ImageController : BaseController
    {
        private readonly IImageService _imageService;
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ImageController(
            IImageService imageService,
            IProductService productService,
            ICategoryService categoryService)
        {
            _imageService = imageService;
            _productService = productService;
            _categoryService = categoryService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            using var stream = file.OpenReadStream();
            var result = await _imageService.UploadImageAsync(stream, file.FileName);

            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);

            return Ok(result);
        }

        [HttpPost("/api/products/{id}/image")]
        public async Task<IActionResult> UploadProductImage(int id, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            using var stream = file.OpenReadStream();
            var uploadResult = await _imageService.UploadImageAsync(stream, file.FileName);

            if (!uploadResult.IsSuccess)
                return StatusCode(uploadResult.StatusCode, uploadResult);

            var result = await _productService.UploadProductImageAsync(id, uploadResult.Data!);
            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);

            return Ok(result);
        }

        [HttpPost("/api/categories/{id}/image")]
        public async Task<IActionResult> UploadCategoryImage(int id, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            using var stream = file.OpenReadStream();
            var uploadResult = await _imageService.UploadImageAsync(stream, file.FileName);

            if (!uploadResult.IsSuccess)
                return StatusCode(uploadResult.StatusCode, uploadResult);

            var result = await _categoryService.UploadCategoryImageAsync(id, uploadResult.Data!);
            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);

            return Ok(result);
        }
    }
}
