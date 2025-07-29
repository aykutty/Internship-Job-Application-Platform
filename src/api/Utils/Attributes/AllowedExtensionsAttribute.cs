using System.ComponentModel.DataAnnotations;

namespace api.Utils.Attributes;

public class AllowedExtensionsAttribute : ValidationAttribute
{
    private readonly string[] _extensions;

    public AllowedExtensionsAttribute(string[] extensions)
    {
        _extensions = extensions;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null)
            return ValidationResult.Success;
        
        var files = new List<IFormFile>();
        
        if (value is IFormFile singleFile)
        {
            files.Add(singleFile);
        }
        else if (value is IEnumerable<IFormFile> fileCollection)
        {
            files.AddRange(fileCollection);
        }
        else
        {
            return ValidationResult.Success;
        }
        foreach (var file in files)
        {
            if (string.IsNullOrEmpty(file.FileName))
                continue;

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_extensions.Contains(extension))
            {
                return new ValidationResult($"Only the following file types are allowed: {string.Join(", ", _extensions)}");
            }
        }

        return ValidationResult.Success;
    }
}
