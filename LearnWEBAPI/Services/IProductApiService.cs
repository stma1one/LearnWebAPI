using LearnWebAPI.Models;

namespace LearnWebAPI.Services;

/// <summary>
/// חוזה השירות לתקשורת עם שרת המוצרים (שלב 4: GET + POST + ParseProductResponse).
/// </summary>
public interface IProductApiService
{
    Task<Product?> GetProductAsync(int id);
    Task<List<Product>> GetProductsAsync(int length = 10);
    Task<string> CreateProductAsync(Product product);
    ProductResponse? ParseProductResponse(string responseJson);
}
