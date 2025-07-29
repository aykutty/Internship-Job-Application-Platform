namespace api.Models;

public class InternshipApplicationFile 
{
    public int Id { get; set; }
    public string FilePath { get; set; }
    public string OriginalFileName { get; set; }
    public int InternshipApplicationFormId { get; set; }
    public InternshipApplicationForm InternshipApplicationForm { get; set; }
}