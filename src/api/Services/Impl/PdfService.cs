using api.Models;
using QuestPDF.Infrastructure;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using Document = QuestPDF.Fluent.Document;

namespace api.Services.Impl;

public class PdfService : IPdfService
{
    private readonly IConfiguration _configuration;

    public PdfService(IConfiguration configuration)
    {
        _configuration = configuration;
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] GeneratePdf(InternshipApplicationForm form)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Content().Column(col =>
                {
                    col.Spacing(15);

                    col.Item().Text("Internship Application Form")
                        .FontSize(20).SemiBold().FontColor(Colors.Black);
                    
                    col.Item().Text("Personal Information")
                        .FontSize(14).SemiBold().FontColor(Colors.Grey.Darken2);
                    col.Item().PaddingTop(1).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                    col.Item().Text($"Name: {form.FirstName} {form.LastName}");
                    col.Item().Text($"Phone Number: {form.PhoneNumber}");
                    col.Item().Text($"Email: {form.Email}");
                    col.Item().Text($"Adress: {form.Adress}");
                    col.Item().Text($"Submitted At: {form.SubmittedAt:yyyy-MM-dd HH:mm}");

                    col.Item().PaddingBottom(1).PaddingTop(20).Text("Academic Information")
                        .FontSize(14).SemiBold().FontColor(Colors.Grey.Darken2);
                    col.Item().PaddingTop(1).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                    col.Item().Text($"University: {form.UniversityName}");
                    col.Item().Text($"Department: {form.Department}");
                    if (form.GPA.HasValue) col.Item().Text($"GPA: {form.GPA:F2}");
                    if (form.GradeYear.HasValue) col.Item().Text($"Grade Year: {form.GradeYear}");

                    col.Item().PaddingBottom(1).PaddingTop(20).Text("Internship Details")
                        .FontSize(14).SemiBold().FontColor(Colors.Grey.Darken2);
                    col.Item().PaddingTop(2).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                    col.Item().Text($"Department: {form.InternshipDepartment}");
                    col.Item().Text($"Type: {form.InternshipType}");
                    col.Item().Text($"Start Date: {form.InternshipStartDate:yyyy-MM-dd}");
                    col.Item().Text($"End Date: {form.InternshipEndDate:yyyy-MM-dd}");
                    col.Item().Text($"Duration: {form.InternshipDurationDays} days");
                    col.Item().Text($"Internship Type: {form.InternshipType}");

                    col.Item().PaddingBottom(1).PaddingTop(20).Text("Documents")
                        .FontSize(14).SemiBold().FontColor(Colors.Grey.Darken2);
                    col.Item().PaddingTop(2).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);

                    col.Item().Container().Border(1).BorderColor(Colors.Blue.Medium)
                        .Background(Colors.Grey.Lighten4).Padding(10).Column(docCol =>
                    {
                        foreach (var file in form.Files)
                        {
                            docCol.Item().PaddingTop(1)
                                .Hyperlink(GetFileUrl(file.Id))
                                .Text($"{file.OriginalFileName}")
                                .FontSize(12)
                                .FontColor(Colors.Blue.Medium);
                        }
                    });
                    col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                    col.Item().AlignCenter().Column(centerCol =>
                    {
                        centerCol.Item().Text(txt =>
                        {
                            txt.Span("Application ID: ").SemiBold();
                            txt.Span($"#{form.Id:D6}");
                        });

                        centerCol.Item().PaddingTop(2).Text(txt =>
                        {
                            txt.Span("Generated on: ").SemiBold();
                            txt.Span(DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                        });
                    });
                });
            });
        });

        return document.GeneratePdf();
    }
    public byte[] GeneratePdf(JobApplicationForm form)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(12));
    
                page.Content().Column(col =>
                {
                    col.Spacing(15);
                    
                    col.Item().Text("Job Application Form")
                        .FontSize(20).SemiBold().FontColor(Colors.Black);
    
                    col.Item().Text("Personal Information")
                        .FontSize(14).SemiBold().FontColor(Colors.Grey.Darken2);
                    col.Item().PaddingTop(1).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                    col.Item().Text($"Name: {form.FirstName} {form.LastName}");
                    col.Item().Text($"Phone: {form.PhoneNumber}");
                    col.Item().Text($"Email: {form.Email}");
                    col.Item().Text($"Address: {form.Adress}");
                    col.Item().Text($"Submitted At: {form.SubmittedAt:yyyy-MM-dd HH:mm}");
    
                    col.Item().PaddingBottom(1).PaddingTop(20).Text("Position Info")
                        .FontSize(14).SemiBold().FontColor(Colors.Grey.Darken2);
                    col.Item().PaddingTop(1).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                    col.Item().Text($"Position: {form.AppliedPosition}");
                    col.Item().Text($"Work Type: {form.WorkingType}");
    
                    if (!string.IsNullOrWhiteSpace(form.ExtraInformation))
                    {
                        col.Item().PaddingTop(10).Text("Additional Info")
                            .FontSize(14).SemiBold().FontColor(Colors.Grey.Darken2);
                        col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                        col.Item().Text(form.ExtraInformation);
                    }
                    
                    col.Item().PaddingBottom(1).PaddingTop(20).Text("Reference Info")
                        .FontSize(14).SemiBold().FontColor(Colors.Grey.Darken2);
                    col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
    
                    if (!string.IsNullOrWhiteSpace(form.ReferenceFirstAndLastname))
                        col.Item().Text($"Name: {form.ReferenceFirstAndLastname}");
                    if (!string.IsNullOrWhiteSpace(form.ReferencePosition))
                        col.Item().Text($"Position: {form.ReferencePosition}");
                    if (!string.IsNullOrWhiteSpace(form.ReferenceCompany))
                        col.Item().Text($"Company: {form.ReferenceCompany}");
                    if (!string.IsNullOrWhiteSpace(form.ReferencePhoneNumber))
                        col.Item().Text($"Phone: {form.ReferencePhoneNumber}");
                    if (!string.IsNullOrWhiteSpace(form.ReferenceEmail))
                        col.Item().Text($"Email: {form.ReferenceEmail}");
    
                    col.Item().PaddingBottom(1).PaddingTop(20).Text("Documents")
                        .FontSize(14).SemiBold().FontColor(Colors.Grey.Darken2);
                    col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                    col.Item().Container().Border(1).BorderColor(Colors.Blue.Medium)
                        .Background(Colors.Grey.Lighten4).Padding(10).Column(docCol =>
                    {
                        foreach (var file in form.Files)
                        {
                            docCol.Item().PaddingTop(1)
                                .Hyperlink(GetFileUrl(file.Id))
                                .Text(file.OriginalFileName)
                                .FontSize(12)
                                .FontColor(Colors.Blue.Medium);
                        }
                    });
    
                    col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                    col.Item().AlignCenter().Column(centerCol =>
                    {
                        centerCol.Item().Text(txt =>
                        {
                            txt.Span("Application ID: ").SemiBold();
                            txt.Span($"#{form.Id:D6}");
                        });
    
                        centerCol.Item().PaddingTop(2).Text(txt =>
                        {
                            txt.Span("Generated on: ").SemiBold();
                            txt.Span(DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                        });
                    });
                });
            });
        });

        return document.GeneratePdf();
    }
    
    private string GetFileUrl(int fileId)
    {
        var baseUrl = _configuration["App:BaseUrl"];
        return $"{baseUrl}/api/files/{fileId}";
    }
    
}