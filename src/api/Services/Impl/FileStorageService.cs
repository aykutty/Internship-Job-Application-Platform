using api.Enums;

namespace api.Services.Impl;

public class FileStorageService : IFileStorageService
{
    private readonly string _rootAbsolutePath;
    private readonly string _baseRelativePath;
    public FileStorageService(IConfiguration configuration, IWebHostEnvironment env)
    {
        _baseRelativePath = configuration["FileStorage:BaseRelativePath"]; 
        _rootAbsolutePath = Path.Combine(env.WebRootPath, _baseRelativePath);

        if (!Directory.Exists(_rootAbsolutePath))
            Directory.CreateDirectory(_rootAbsolutePath);
    }
    
    public async Task<string> SaveFileAsync(IFormFile file, ApplicationType type)
    {
        var today = DateTime.UtcNow;
        var datePath = Path.Combine(type.ToString(),
            today.Year.ToString(),
            today.Month.ToString(),
            today.Day.ToString()); 
        
        var targetFolder = Path.Combine(_rootAbsolutePath, datePath);
        if (!Directory.Exists(targetFolder))
            Directory.CreateDirectory(targetFolder);

        var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
        var fullFilePath = Path.Combine(targetFolder, fileName);

        using var stream = new FileStream(fullFilePath, FileMode.Create);
        await file.CopyToAsync(stream);
        
        var relativePath = Path.Combine(_baseRelativePath, datePath, fileName
        ).Replace("\\", "/");

        return relativePath;
    }

    public async Task<List<string>> SaveFilesAsync(List<IFormFile> files, ApplicationType type)
    {
        var paths = new List<string>();
        foreach (var file in files)
        {
            if (file.Length > 0)
                paths.Add(await SaveFileAsync(file, type));
        }

        return paths;
    }
}