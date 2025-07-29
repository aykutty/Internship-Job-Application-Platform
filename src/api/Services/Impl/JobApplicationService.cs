using api.DTOs;
using api.Enums;
using api.Repository;
using api.Utils.Mappers.Job;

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
        var isHuman = await _recaptchaService.ValidateAsync(dto.RecaptchaToken);
        if (!isHuman)
        {
            throw new UnauthorizedAccessException("reCAPTCHA validation failed");
        }
        
        try
        {
            var form = JobApplicationMapper.ToFormEntity(dto);
            
            if (dto.Files != null && dto.Files.Any())
            {
                var savedPaths = await _fileStorageService.SaveFilesAsync(dto.Files, ApplicationType.Job);
                var fileEntities = JobFileMapper.ToFileEntity(dto.Files, savedPaths); 
                form.Files = fileEntities;
            }
            
            await _repository.AddAsync(form);
            
            var pdfBytes = _pdfService.GeneratePdf(form);
            
            var pdfFileName = $"Application_{form.Id:D6}.pdf";
            await _emailService.SendEmailAsync(pdfBytes, pdfFileName, ApplicationType.Job);
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Failed to submit job application", ex);
        }
    }
}