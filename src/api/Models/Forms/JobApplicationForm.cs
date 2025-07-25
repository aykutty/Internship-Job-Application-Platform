namespace api.Models;

public class JobApplicationForm : ApplicationForm
{
    public ICollection<JobApplicationFile> Files { get; set; } = new List<JobApplicationFile>();
}