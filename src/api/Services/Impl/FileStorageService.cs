using api.Enums;

namespace api.Services.Impl;

public class FileStorageService : IFileStorageService
{
    private readonly string _basePath;
    private readonly string _baseRelativePath;

    public FileStorageService(IConfiguration configuration, IWebHostEnvironment env)
    {
        _baseRelativePath = configuration["FileStorage:BasePath"]; 
        _basePath = Path.Combine(env.ContentRootPath, _baseRelativePath);

        if (!Directory.Exists(_basePath))
            Directory.CreateDirectory(_basePath);
    }
    
    public async Task<string> SaveFileAsync(IFormFile file, ApplicationType type)
    {
        var today = DateTime.UtcNow;
        var year = today.Year.ToString();
        var month = today.Month.ToString();
        var day = today.Day.ToString();
        
        var subFolder = type switch
        {
            ApplicationType.Job => "Job",
            ApplicationType.Internship => "Internship"
        };

        var datePath = Path.Combine(subFolder, year, month, day); 
        var fullFolderPath = Path.Combine(_basePath, datePath);
        
        if (!Directory.Exists(fullFolderPath))
            Directory.CreateDirectory(fullFolderPath);

        var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
        var fullFilePath = Path.Combine(fullFolderPath, fileName);

        using var stream = new FileStream(fullFilePath, FileMode.Create);
        await file.CopyToAsync(stream);
        
        var relativePath = Path.Combine(_baseRelativePath ?? "", datePath, fileName
        ).Replace("\\", "/");

        return relativePath;
    }

    public async Task<List<string>> SaveFilesAsync(List<IFormFile> files, ApplicationType type)
    {
        var savedPaths = new List<string>();

        if (files == null || files.Count == 0)
            return savedPaths; 

        foreach (var file in files)
        {
            if (file == null || file.Length == 0)
                continue; 

            var path = await SaveFileAsync(file, type);
            savedPaths.Add(path);
        }

        return savedPaths;
    }
}