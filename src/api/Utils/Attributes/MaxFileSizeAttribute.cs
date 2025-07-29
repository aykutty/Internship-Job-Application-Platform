using System.ComponentModel.DataAnnotations;

namespace api.Utils.Attributes;

public class MaxFileSizeAttribute : ValidationAttribute
{
    private readonly int _maxFileSize;

    public MaxFileSizeAttribute(int maxFileSize)
    {
        _maxFileSize = maxFileSize;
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
            if (file.Length > _maxFileSize)
            {
                var maxSizeMb = _maxFileSize / (1024 * 1024);
                return new ValidationResult($"File size cannot exceed {maxSizeMb} MB.");
            }
        }

        return ValidationResult.Success;
    }
}
