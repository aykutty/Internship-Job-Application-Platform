using api.DTOs;
using api.Enums;
using api.Repository;
using api.Utils.Mappers.Internship;

namespace api.Services.Impl;

public class InternshipApplicationService : IInternshipApplicationService
{
    
    private readonly IRecaptchaService _recaptchaService;
    private readonly IFileStorageService _fileStorageService;
    private readonly IApplicationFormRepository _repository;
    private readonly IPdfService _pdfService;
    private readonly IMailService _emailService;
    public InternshipApplicationService(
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
    
    public async Task SubmitFormAsync(InternshipApplicationFormDto dto)
    {
        var isHuman = await _recaptchaService.ValidateAsync(dto.RecaptchaToken);
        if (!isHuman)
        {
            throw new UnauthorizedAccessException("reCAPTCHA validation failed");
        }

        try
        {
            var form = InternshipApplicationMapper.ToFormEntity(dto);
            
            if (dto.Files != null && dto.Files.Any())
            {
                var savedPaths = await _fileStorageService.SaveFilesAsync(dto.Files, ApplicationType.Internship);
                var fileEntities = InternshipFileMapper.ToFileEntity(dto.Files, savedPaths); 
                form.Files = fileEntities;
                
            }
            
            await _repository.AddAsync(form);
            
            var pdfBytes = _pdfService.GeneratePdf(form);
            
            var pdfFileName = $"Application_{form.Id:D6}.pdf";
            await _emailService.SendEmailAsync(pdfBytes, pdfFileName, ApplicationType.Internship);
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Failed to submit internship application", ex);
        }


    }
}