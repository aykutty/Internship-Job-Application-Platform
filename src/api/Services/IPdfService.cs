using api.Models;

namespace api.Services;

public interface IPdfService
{
    byte[] GeneratePdf(InternshipApplicationForm form);
    byte[] GeneratePdf(JobApplicationForm form);
}