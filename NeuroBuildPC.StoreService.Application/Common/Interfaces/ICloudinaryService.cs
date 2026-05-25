using Microsoft.AspNetCore.Http;

namespace NeuroBuildPC.StoreService.Application.Common.Interfaces;

public interface ICloudinaryService
{
	Task<(string SecureUrl, string PublicId)?> UploadImageAsync(IFormFile file);
	Task<bool> DeleteImageAsync(string publicId);
}
