using api.DTOs;

namespace api.Services;

public interface IJobApplicationService
{
    Task SubmitFormAsync(JobApplicationFormDto dto);
}