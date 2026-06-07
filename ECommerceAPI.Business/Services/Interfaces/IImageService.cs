using ECommerceAPI.Common.Helpers;

namespace ECommerceAPI.Business.Services.Interfaces
{
    public interface IImageService
    {
        Task<Result<string>> UploadImageAsync(Stream imageStream, string fileName);
    }
}
