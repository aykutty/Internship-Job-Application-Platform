using api.Enums;
using api.Models;
using api.Repository;
using Microsoft.AspNetCore.StaticFiles;

namespace api.Services.Impl;

public class FileService : IFileService
{
    private readonly IApplicationFormRepository _repository;
    private readonly FileExtensionContentTypeProvider _contentTypeProvider;
    private readonly string _webRootPath;

    public FileService(IApplicationFormRepository repository, IWebHostEnvironment env)
    {
        _repository = repository;
        _contentTypeProvider = new FileExtensionContentTypeProvider();
        _webRootPath = env.WebRootPath;
    }
    public async Task<(byte[] fileBytes, string contentType, string fileName)> GetFileAsync(ApplicationType type, int fileId)
    {
        string? relativePath = null;
        string? fileName = null;
        
        switch (type)
        {
            case ApplicationType.Internship:
            {
                var fileEntity = await _repository.GetFileByIdAsync<InternshipApplicationFile>(fileId);
                if (fileEntity == null)
                    throw new FileNotFoundException("File not found");

                relativePath = fileEntity.FilePath;
                fileName = fileEntity.OriginalFileName;
                break;
            }
            case ApplicationType.Job:
            {
                var fileEntity = await _repository.GetFileByIdAsync<JobApplicationFile>(fileId);
                if (fileEntity == null)
                    throw new FileNotFoundException("File not found");

                relativePath = fileEntity.FilePath;
                fileName = fileEntity.OriginalFileName;
                break;
            }
        }
        
        var fullPath = Path.Combine(_webRootPath, relativePath);

        if (!File.Exists(fullPath))
            throw new FileNotFoundException("Physical file not found on disk.");

        var fileBytes = await File.ReadAllBytesAsync(fullPath);

        if (!_contentTypeProvider.TryGetContentType(fullPath, out var contentType))
        {
            contentType = "application/octet-stream";
        }

        return (fileBytes, contentType, fileName!);
        
    }
}