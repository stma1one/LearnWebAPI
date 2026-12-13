namespace LearnWebAPI.Models;

/// <summary>
/// מחלקת תגובה (Response Model) הבנויה לפי מבנה ה-JSON שהשרת מחזיר בבקשות POST / PUT.
/// איננו מניחים שמבנה התשובה זהה תמיד למוצר שנשלח.
/// </summary>
public class ProductResponse
{
    public int Id { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string Currency { get; set; } = string.Empty;
}
