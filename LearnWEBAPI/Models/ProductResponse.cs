using System.Text.Json.Serialization;

namespace LearnWebAPI.Models;

/// <summary>
/// מחלקת תגובה (Response Model) הבנויה לפי מבנה ה-JSON שהשרת מחזיר בבקשות POST / PUT.
/// תגיות [JsonPropertyName] מגדירות את המיפוי המפורש בין שמות השדות ב-JSON למאפייני C#.
/// </summary>
public class ProductResponse
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("productName")]
    public string ProductName { get; set; } = string.Empty;

    [JsonPropertyName("price")]
    public decimal Price { get; set; }

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;
}