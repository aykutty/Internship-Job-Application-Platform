using api.Enums;

namespace api.Services;

public interface IFileService
{
    public Task<(byte[] fileBytes, string contentType, string fileName)> GetFileAsync(ApplicationType type,int fileId);
}