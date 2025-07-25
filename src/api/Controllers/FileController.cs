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
    
    [HttpGet("{fileId}")]
    public async Task<IActionResult> GetFile(int fileId)
    {
        try
        {
            var (fileBytes, contentType, fileName) = await _fileService.GetFileAsync(fileId);
            return File(fileBytes, contentType, fileName);
        }
        catch (FileNotFoundException)
        {
            return NotFound();
        }
    }
}