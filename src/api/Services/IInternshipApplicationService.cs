using api.DTOs;

namespace api.Services;

public interface IInternshipApplicationService
{
    Task SubmitFormAsync(InternshipApplicationFormDto dto);
}