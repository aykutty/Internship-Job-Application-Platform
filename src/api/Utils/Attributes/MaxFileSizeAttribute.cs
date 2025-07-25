using System.ComponentModel.DataAnnotations;

namespace api.Attributes;

public class MaxFileSizeAttribute : ValidationAttribute
{
    private readonly int _maxFileSize;

    public MaxFileSizeAttribute(int maxFileSize)
    {
        _maxFileSize = maxFileSize;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var files = value as IEnumerable<IFormFile>;
        if (files != null)
        {
            foreach (var file in files)
            {
                if (file.Length > _maxFileSize)
                {
                    return new ValidationResult($"Maximum file size is {_maxFileSize / (1024 * 1024)} MB.");
                }
            }
        }

        return ValidationResult.Success;
    }
}
