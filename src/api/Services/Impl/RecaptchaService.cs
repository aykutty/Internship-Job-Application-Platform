using System.Text.Json;

namespace api.Services.Impl;

public class RecaptchaService : IRecaptchaService
{
    private readonly HttpClient _httpClient;
    private readonly string _secretKey;
    
    public RecaptchaService(HttpClient httpClient, IConfiguration _configuration )
    {
        _httpClient = httpClient;
        _secretKey = _configuration["ReCaptcha:SecretKey"];
    }
    
    public async Task<bool> ValidateAsync(string token)
    {
        if (string.IsNullOrEmpty(token)) return false;
        
        using var content = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("secret", _secretKey),
            new KeyValuePair<string, string>("response", token)
        });

        using var response = await _httpClient.PostAsync("https://www.google.com/recaptcha/api/siteverify", content);
        var json = await response.Content.ReadAsStringAsync();
        
        using var doc = JsonDocument.Parse(json);
        return doc.RootElement.GetProperty("success").GetBoolean();
    }
}