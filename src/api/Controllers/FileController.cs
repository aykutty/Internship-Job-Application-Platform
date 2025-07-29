using api.Enums;
using api.Services;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/files")]
public class FileController : ControllerBase
{
    private readonly IFileService _fileService;

    public FileController(IFileService fileService)
    {
        _fileService = fileService;
    }
    
    [HttpGet("internship/{fileId}")]
    public async Task<IActionResult> GetInternshipFile(int fileId)
    {
        return await GetFile(ApplicationType.Internship, fileId);
    }

    [HttpGet("job/{fileId}")]
    public async Task<IActionResult> GetJobFile(int fileId)
    {
        return await GetFile(ApplicationType.Job, fileId);
    }
    
    private async Task<IActionResult> GetFile(ApplicationType type, int fileId)
    {
        try
        {
            var (fileBytes, contentType, fileName) = await _fileService.GetFileAsync(type, fileId);
            var encodedFileName = Uri.EscapeDataString(fileName);
            Response.Headers.Add("Content-Disposition", $"inline; filename*=UTF-8''{encodedFileName}");
            return File(fileBytes, contentType);
        }
        catch (FileNotFoundException)
        {
            return NotFound();
        }
    }
    
}