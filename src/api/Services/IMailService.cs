namespace api.Services;

public interface IMailService
{
    Task SendEmailAsync(byte[] pdfBytes, string fileName);
}