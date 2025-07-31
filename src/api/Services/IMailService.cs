using api.Enums;

namespace api.Services;

public interface IMailService
{
    Task SendEmailAsync(byte[] pdfBytes, string fileName, ApplicationType type);
}