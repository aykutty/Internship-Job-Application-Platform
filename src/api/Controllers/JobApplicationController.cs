using api.DTOs;
using api.Services;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/application/job")]
public class JobApplicationController : ControllerBase
{
    private readonly IJobApplicationService _jobService;
    
    public JobApplicationController(IJobApplicationService jobService)
    {
        _jobService = jobService;
    }
    
    [HttpPost]
    [Route("submit")]
    public async Task<IActionResult> SubmitFormAsync([FromForm] JobApplicationFormDto dto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            return BadRequest(new { Errors = errors });
        }
        try
        {
            await  _jobService.SubmitFormAsync(dto);
            return Ok(new { message = "Form submitted succesfully" });
        }
        catch (ApplicationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}