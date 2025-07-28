using api.Enums;

namespace api.Services;

public interface IFileStorageService
{
    Task<string> SaveFileAsync(IFormFile file, ApplicationType type);
    public Task<List<string>> SaveFilesAsync(List<IFormFile> files, ApplicationType type);
}