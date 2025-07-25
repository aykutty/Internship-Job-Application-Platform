using api.DTOs;
using api.Repository;

namespace api.Services.Impl;

public class JobApplicationService : IJobApplicationService
{
    
    private readonly IRecaptchaService _recaptchaService;
    private readonly IFileStorageService _fileStorageService;
    private readonly IApplicationFormRepository _repository;
    private readonly IPdfService _pdfService;
    private readonly IMailService _emailService;
    public JobApplicationService(
        IRecaptchaService recaptchaService,
        IFileStorageService fileStorageService,
        IApplicationFormRepository repository,
        IPdfService pdfService,
        IMailService emailService)
    {
        _recaptchaService = recaptchaService;
        _fileStorageService = fileStorageService;
        _repository = repository;
        _pdfService = pdfService;
        _emailService = emailService;
    }
    
    public async Task SubmitFormAsync(JobApplicationFormDto dto)
    {
    }
}