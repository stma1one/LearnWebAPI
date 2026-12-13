using System.Text.Json.Serialization;

namespace LearnWebAPI.Models;

/// <summary>
/// פרטי המשתמש המחובר המוחזרים בתוך תשובת ה-JSON של auth/login.
/// </summary>
public class AuthUser
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
}
