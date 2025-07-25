using api.Repository;
using api.Repository.Impl;
using Microsoft.AspNetCore.StaticFiles;

namespace api.Services.Impl;

public class FileService : IFileService
{
    private readonly IApplicationFormRepository _repository;
    private readonly string _basePath;
    private readonly FileExtensionContentTypeProvider _contentTypeProvider;

    public FileService(IApplicationFormRepository repository, IConfiguration configuration)
    {
        _repository = repository;
        _basePath = configuration["FileStorage:BasePath"];
        _contentTypeProvider = new FileExtensionContentTypeProvider();
    }
    public Task<(byte[] fileBytes, string contentType, string fileName)> GetFileAsync(int fileId)
    {
        throw new NotImplementedException();
    }
}