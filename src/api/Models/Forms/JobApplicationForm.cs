namespace api.Models;

public class JobApplicationForm : ApplicationForm
{
    public string AppliedPosition { get; set; }
    
    public string WorkingType { get; set; }
    
    public string? ExtraInformation { get; set; }
    
    public string? ReferenceFirstAndLastname { get; set; }
    public string? ReferencePosition { get; set; }
    public string? ReferenceCompany { get; set; }
    public string? ReferencePhoneNumber { get; set; }
    public string? ReferenceEmail { get; set; }
    public ICollection<JobApplicationFile> Files { get; set; } = new List<JobApplicationFile>();
}