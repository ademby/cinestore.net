using CineStore.Services.ServiceContracts;

namespace CineStore.Services.Services;

public class ImageUploaderService(IWebHostEnvironment webHostEnvironment) : IImageUploaderService
{
    public async Task<string> SaveImageAsync(IFormFile image)
    {
        var fileName = Guid.NewGuid() + "-" + Path.GetFileName(image!.FileName);
        var path = Path.Combine(webHostEnvironment.WebRootPath, "images", fileName);
        using (var stream = new FileStream(path, FileMode.Create))
        {
            await image.CopyToAsync(stream);
            stream.Close();
        }
        return fileName;
    }
}