namespace api.Services;

public interface IFileService
{
    public Task<(byte[] fileBytes, string contentType, string fileName)> GetFileAsync(int fileId);
}