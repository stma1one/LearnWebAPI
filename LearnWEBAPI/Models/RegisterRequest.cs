using System.Text.Json.Serialization;

namespace LearnWebAPI.Models;

/// <summary>
/// מודל גוף בקשת יצירת חשבון חדש (POST /users).
/// </summary>
public class RegisterRequest
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;
}
