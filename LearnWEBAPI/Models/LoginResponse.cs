using System.Text.Json.Serialization;

namespace LearnWebAPI.Models;

/// <summary>
/// מחלקת התגובה של auth/login.
/// שימו לב לשדה expires_in (snake_case ב-JSON):
/// תגית [JsonPropertyName("expires_in")] חיונית כאן משום ש-JsonSerializerDefaults.Web מטפל רק ב-camelCase.
/// </summary>
public class LoginResponse
{
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("token")]
    public string Token { get; set; } = string.Empty;

    [JsonPropertyName("expires_in")]
    public int ExpiresIn { get; set; }

    [JsonPropertyName("user")]
    public AuthUser? User { get; set; }
}
