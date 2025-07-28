using System.ComponentModel.DataAnnotations;
using api.Attributes;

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
    
    [Required(ErrorMessage = "Adress is required.")]
    public string Adress { get; set; }
    
    [Required(ErrorMessage = "Cannot be empty.")]
    public string UniversityName { get; set; }
    [Required(ErrorMessage = "Cannot be empty.")]
    public string Department { get; set; }
    [Required(ErrorMessage = "Cannot be empty.")]
    public double? GPA { get; set; }
    [Required(ErrorMessage = "Cannot be empty.")]
    public int? GradeYear { get; set; }
    
    [Required(ErrorMessage = "Cannot be empty.")]
    public string InternshipDepartment { get; set; }     
    [Required(ErrorMessage = "Cannot be empty.")]
    public DateTime InternshipStartDate { get; set; }     
    [Required(ErrorMessage = "Cannot be empty.")]
    public DateTime InternshipEndDate { get; set; }       
    [Required(ErrorMessage = "Cannot be empty.")]
    public int InternshipDurationDays { get; set; }      
    [Required(ErrorMessage = "Cannot be empty.")]
    public string InternshipType { get; set; } 
    
    [Required]
    [AllowedExtensions(new[] { ".pdf", ".docx" })]
    [MaxFileSize(25 * 1024 * 1024)]
    public List<IFormFile> Files { get; set; } = new();
    
}