using System.Text.Json;
using LearnWebAPI.Models;

namespace LearnWebAPI.Services;

/// <summary>
/// שירות מדומה (Mockup Service) לשלב 2 — מדמה את תהליך העבודה מול WebService (JSON <-> C#)
/// ללא שליחת בקשות רשת אמיתיות וללא HttpClient.
/// כל לוגיקת ה-JsonSerializer מרוכזת כאן ולא ב-ViewModel, לשמירה על Separation of Concerns.
/// </summary>
public class MockProductApiService : IProductApiService
{
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private static readonly Dictionary<int, string> SimulatedServerResponses = new()
    {
        [1] = """
              {
                "id": 1,
                "productName": "Wireless Bluetooth Headphones",
                "description": "Over-ear headphones with noise cancellation.",
                "category": "Electronics",
                "price": 129.99,
                "stock": 120,
                "currency": "USD"
              }
              """,
        [2] = """
              {
                "id": 2,
                "productName": "Mechanical Gaming Keyboard",
                "description": "RGB backlit keyboard with tactile switches.",
                "category": "Electronics",
                "price": 89.50,
                "stock": 45,
                "currency": "USD"
              }
              """,
        [3] = """
              {
                "id": 3,
                "productName": "Smart Fitness Watch",
                "description": "Water-resistant sports watch with heart rate monitor.",
                "category": "Wearables",
                "price": 199.00,
                "stock": 30,
                "currency": "EUR"
              }
              """
    };

    public string SerializeProduct(Product product)
    {
        return JsonSerializer.Serialize(product, _jsonOptions);
    }

    public Product? DeserializeProduct(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        return JsonSerializer.Deserialize<Product>(json, _jsonOptions);
    }

    public string GetSampleJsonWithExtraFields()
    {
        return SimulatedServerResponses[1];
    }

    /// <summary>
    /// מדמה קבלת תשובת JSON משרת חיצוני והמרתה לאובייקט Product (ללא HttpClient).
    /// </summary>
    public async Task<Product?> GetProductAsync(int id)
    {
        await Task.Delay(120); // הדמיית השהיית רשת קצרה
        if (!SimulatedServerResponses.TryGetValue(id, out string? simulatedJson))
        {
            return null;
        }

        return DeserializeProduct(simulatedJson);
    }

    /// <summary>
    /// מדמה קבלת מערך JSON של מוצרים מהשרת והמרתו לרשימת Product (ללא HttpClient).
    /// </summary>
    public async Task<List<Product>> GetProductsAsync(int length = 10)
    {
        await Task.Delay(120);
        string arrayJson = "[" + string.Join(",", SimulatedServerResponses.Values.Take(length)) + "]";
        return JsonSerializer.Deserialize<List<Product>>(arrayJson, _jsonOptions) ?? new List<Product>();
    }
}
