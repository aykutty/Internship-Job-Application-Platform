namespace api.Models;

public class JobApplicationFile
{
    public int Id { get; set; }
    public string FilePath { get; set; }
    public string OriginalFileName { get; set; }
    public int JobApplicationFormId { get; set; }
    public JobApplicationForm JobApplicationForm { get; set; }
}