namespace api.Models;

public abstract class ApplicationForm
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PhoneNumber {get; set;}
    public string Email { get; set; }
    
    public string Adress { get; set; }
    
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    
}