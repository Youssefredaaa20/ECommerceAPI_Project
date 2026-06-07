using ECommerceAPI.Business.Services.Interfaces;
using ECommerceAPI.Common.Helpers;

namespace ECommerceAPI.Business.Services.Implementations
{
    public class ImageService : IImageService
    {
        private readonly string _uploadPath;

        public ImageService(string uploadPath)
        {
            _uploadPath = uploadPath;

            if (!Directory.Exists(_uploadPath))
                Directory.CreateDirectory(_uploadPath);
        }

        public async Task<Result<string>> UploadImageAsync(Stream imageStream, string fileName)
        {
            try
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var extension = Path.GetExtension(fileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                    return Result<string>.Failure("Invalid file type. Allowed types: jpg, jpeg, png, gif, webp.");

                var uniqueFileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(_uploadPath, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await imageStream.CopyToAsync(fileStream);
                }

                var imageUrl = $"/uploads/{uniqueFileName}";
                return Result<string>.Success(imageUrl, "Image uploaded successfully.");
            }
            catch (Exception ex)
            {
                return Result<string>.Failure($"Image upload failed: {ex.Message}", 500);
            }
        }
    }
}
