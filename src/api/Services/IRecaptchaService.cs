namespace api.Services;

public interface IRecaptchaService
{
    Task<bool> ValidateAsync(string token);
}