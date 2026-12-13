namespace LearnWebAPI.Models;

/// <summary>
/// מייצג מוצר בודד באפליקציה.
/// ארבעת המאפיינים תואמים לשדות המוצגים בסדרת סרטוני ה-WebAPI (מבוסס על jsonmockapi.com).
/// </summary>
public class Product
{
    public int Id { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string Currency { get; set; } = "USD";
}
