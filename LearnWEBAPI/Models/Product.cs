using System.Text.Json.Serialization;

namespace LearnWebAPI.Models;

/// <summary>
/// מייצג מוצר בודד באפליקציה.
/// תגיות [JsonPropertyName] ממפות במפורש כל שדה JSON מהשרת למאפיין ה-C# המתאים.
/// </summary>
public class Product
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("productName")]
    public string ProductName { get; set; } = string.Empty;

    [JsonPropertyName("price")]
    public decimal Price { get; set; }

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = "USD";
}