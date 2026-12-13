using LearnWebAPI.Models;

namespace LearnWebAPI.Services;

/// <summary>
/// חוזה השירות לתקשורת עם שרת המוצרים (שלב 3: פעולות GET).
/// הפרדה לממשק מאפשרת הזרקת תלויות (DI) ובדיקות יחידה ללא תלות ברשת.
/// </summary>
public interface IProductApiService
{
    Task<Product?> GetProductAsync(int id);
    Task<List<Product>> GetProductsAsync(int length = 10);
}
