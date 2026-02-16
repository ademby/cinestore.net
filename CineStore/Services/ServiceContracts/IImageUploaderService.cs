namespace CineStore.Services.ServiceContracts;

public interface IImageUploaderService
{
    public Task<string> SaveImageAsync(IFormFile image);
}