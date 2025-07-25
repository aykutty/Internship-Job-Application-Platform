using api.DTOs;
using api.Services;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/application/internship")]
public class InternshipApplicationController : ControllerBase
{
    private readonly IInternshipApplicationService _internshipService;
    
    public InternshipApplicationController(IInternshipApplicationService internshipService)
    {
        _internshipService = internshipService;
    }

    [HttpPost]
    [Route("submit")]
    public async Task<IActionResult> SubmitFormAsync([FromForm] InternshipApplicationFormDto dto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            return BadRequest(new { Errors = errors });
        }
        try
        {
            await _internshipService.SubmitFormAsync(dto);
            return Ok(new { message = "Form submitted succesfully" });
        }
        catch (ApplicationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    
}