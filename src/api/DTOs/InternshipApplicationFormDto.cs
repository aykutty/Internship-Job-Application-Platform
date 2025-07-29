using System.ComponentModel.DataAnnotations;
using api.Utils.Attributes;

namespace api.DTOs;

public class InternshipApplicationFormDto
{
    
    [Required(ErrorMessage = "Recaptcha token is required.")]
    public string RecaptchaToken { get; set; }
    
    [Required(ErrorMessage = "First name is required.")]
    [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters.")]
    public string LastName { get; set; }
    
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Phone number is required.")]
    [Phone(ErrorMessage = "Invalid phone number format.")]
    public string PhoneNumber { get; set; }
    
    [Required(ErrorMessage = "Address is required.")]
    public string Adress { get; set; }
    
    [Required(ErrorMessage = "University name is required.")]
    public string UniversityName { get; set; }
    
    [Required(ErrorMessage = "Department is required.")]
    public string Department { get; set; }
    
    [Required(ErrorMessage = "GPA is required.")]
    [Range(0.0, 4.0, ErrorMessage = "GPA must be between 0.0 and 4.0")]
    public double? GPA { get; set; }
    
    [Required(ErrorMessage = "Grade year is required.")]
    public int? GradeYear { get; set; }
    
    [Required(ErrorMessage = "Internship department is required.")]
    public string InternshipDepartment { get; set; }
    
    [Required(ErrorMessage = "Start date is required.")]
    public DateTime InternshipStartDate { get; set; }
    
    [Required(ErrorMessage = "End date is required.")]
    public DateTime InternshipEndDate { get; set; }
    
    [Required(ErrorMessage = "Duration is required.")]
    [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
    public int InternshipDurationDays { get; set; }     
    [Required(ErrorMessage = "Cannot be empty.")]
    public string InternshipType { get; set; } 
    
    [AllowedExtensions(new[] { ".pdf"})]
    [MaxFileSize(20 * 1024 * 1024)]
    public List<IFormFile>? Files { get; set; }
    
}