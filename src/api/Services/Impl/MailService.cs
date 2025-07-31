using System.Net;
using System.Net.Mail;
using api.Configurations;
using api.Enums;
using Microsoft.Extensions.Options;

namespace api.Services.Impl;

public class MailService : IMailService
{
    private readonly MailOptions _mailOptions;

    public MailService(IOptions<MailOptions> mailOptions)
    {
        _mailOptions = mailOptions.Value;
    }

    public async Task SendEmailAsync(byte[] pdfBytes, string fileName, ApplicationType type)
    {
        using var message = new MailMessage();
        message.From = new MailAddress(_mailOptions.Username);
        message.To.Add(_mailOptions.AdminEmail);
        message.Subject = "New Application";
        message.Body = $"New {type.ToString().ToLower()} application received. Summary of the application is attached.";
        message.IsBodyHtml = false;

        var attachment = new Attachment(new MemoryStream(pdfBytes), fileName, "application/pdf");
        message.Attachments.Add(attachment);

        using var smtpClient = new SmtpClient(_mailOptions.Host, _mailOptions.Port)
        {
            Credentials = new NetworkCredential(_mailOptions.Username, _mailOptions.Password),
            EnableSsl = true
        };
        await smtpClient.SendMailAsync(message);
    }
}