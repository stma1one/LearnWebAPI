using LearnWebAPI.Models;

namespace LearnWebAPI.Services;

/// <summary>
/// חוזה השירות המלא לתקשורת CRUD מול שרת המוצרים (שלב 5: GET, POST, PUT, DELETE).
/// </summary>
public interface IProductApiService
{
    Task<Product?> GetProductAsync(int id);
    Task<List<Product>> GetProductsAsync(int length = 10);
    Task<string> CreateProductAsync(Product product);
    Task<string> UpdateProductAsync(int id, Product product);
    Task<string> DeleteProductAsync(int id);
    ProductResponse? ParseProductResponse(string responseJson);
}
