using api.Services;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/application/job")]
public class JobApplicationController : ControllerBase
{
    private readonly IJobApplicationService _service;
    
    public JobApplicationController(IJobApplicationService service)
    {
        _service = service;
    }
}