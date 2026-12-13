using System.Text.Json.Serialization;

namespace LearnWebAPI.Models;

/// <summary>
/// מודל גוף בקשת ההתחברות הנשלח ב-POST לנתיב auth/login.
/// </summary>
public class LoginRequest
{
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;
}
