using System.ComponentModel.DataAnnotations;
using api.Attributes;

namespace api.DTOs;

public class JobApplicationFormDto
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
    
    [Required(ErrorMessage = "Position applied for is required.")]
    public string AppliedPosition { get; set; }

    [Required(ErrorMessage = "Work type is required.")]
    public string WorkingType { get; set; } 

    [StringLength(1200, ErrorMessage = "Extra information cannot exceed 1200 characters.")]
    public string ExtraInformation { get; set; } 
    
    [StringLength(50, ErrorMessage = "Reference name is too long.")]
    public string ReferenceFirstandLastname { get; set; }
    
    [StringLength(40, ErrorMessage = "Reference position is too long.")]
    public string ReferencePosition { get; set; }
    
    [StringLength(100, ErrorMessage = "Company name is too long.")]
    public string ReferenceCompany { get; set; }

    [Phone(ErrorMessage = "Invalid phone number format.")]
    public string ReferencePhoneNumber { get; set; }

    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string ReferenceEmail { get; set; }
    
    [AllowedExtensions(new[] { ".pdf", ".docx" })]
    [MaxFileSize(25 * 1024 * 1024)]
    public List<IFormFile>? Files { get; set; } 

}