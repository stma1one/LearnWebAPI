using LearnWebAPI.Models;

namespace LearnWebAPI.Services;

/// <summary>
/// חוזה השירות לשלב 2: מפריד את אחריות הסריאליזציה והדמיית השירות מה-ViewModel (Separation of Concerns).
/// בשלב 3 נחליף את MockProductApiService במימוש אמיתי עם HttpClient בלי לשנות את ה-ViewModel!
/// </summary>
public interface IProductApiService
{
    string SerializeProduct(Product product);
    Product? DeserializeProduct(string json);
    string GetSampleJsonWithExtraFields();
    Task<Product?> GetProductAsync(int id);
    Task<List<Product>> GetProductsAsync(int length = 10);
}
