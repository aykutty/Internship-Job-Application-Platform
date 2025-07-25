namespace api.Models;

public class InternshipApplicationForm : ApplicationForm
{
    public string UniversityName { get; set; }
    public string Department { get; set; }
    public double? GPA { get; set; }
    public int? GradeYear { get; set; }
    public string InternshipDepartment { get; set; }
    public DateTime InternshipStartDate { get; set; }
    public DateTime InternshipEndDate { get; set; }
    public int InternshipDurationDays { get; set; }
    public string InternshipType { get; set; }
    
    public ICollection<InternshipApplicationFile> Files { get; set; } = new List<InternshipApplicationFile>();

}