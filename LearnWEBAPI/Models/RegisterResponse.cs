using System.Text.Json.Serialization;

namespace LearnWebAPI.Models;

/// <summary>
/// מודל התגובה של יצירת חשבון חדש (HTTP 201 Created מ-POST /users).
/// </summary>
public class RegisterResponse
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;
}
