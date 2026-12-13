using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using LearnWebAPI.Models;

namespace LearnWebAPI.Services;

/// <summary>
/// שירות התקשורת המלא מול JSONMockAPI (GET, POST, PUT, DELETE).
/// </summary>
public class ProductApiService : IProductApiService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

    public ProductApiService()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(APIConfig.BaseUrl)
        };
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public ProductApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        if (_httpClient.BaseAddress == null)
        {
            _httpClient.BaseAddress = new Uri(APIConfig.BaseUrl);
        }
    }

    public async Task<Product?> GetProductAsync(int id)
    {
        HttpResponseMessage response = await _httpClient.GetAsync($"products/{id}");
        response.EnsureSuccessStatusCode();

        string json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<Product>(json, _jsonOptions);
    }

    public async Task<List<Product>> GetProductsAsync(int length = 10)
    {
        HttpResponseMessage response = await _httpClient.GetAsync($"products?length={length}");
        response.EnsureSuccessStatusCode();

        string json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<Product>>(json, _jsonOptions) ?? new List<Product>();
    }

    public async Task<string> CreateProductAsync(Product product)
    {
        string json = JsonSerializer.Serialize(product, _jsonOptions);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage response = await _httpClient.PostAsync("products", content);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    /// <summary>
    /// מעדכן מוצר קיים באמצעות HTTP PUT לנתיב products/{id}.
    /// הכתובת אומרת איזה מוצר, והגוף (JSON מלא של המוצר) אומר מה הוא צריך להיות.
    /// </summary>
    public async Task<string> UpdateProductAsync(int id, Product product)
    {
        string json = JsonSerializer.Serialize(product, _jsonOptions);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage response = await _httpClient.PutAsync($"products/{id}", content);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    /// <summary>
    /// מוחק מוצר באמצעות HTTP DELETE לנתיב products/{id}.
    /// אין צורך בגוף בקשה ולכן אין כאן Serialize.
    /// </summary>
    public async Task<string> DeleteProductAsync(int id)
    {
        HttpResponseMessage response = await _httpClient.DeleteAsync($"products/{id}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    public ProductResponse? ParseProductResponse(string responseJson)
    {
        if (string.IsNullOrWhiteSpace(responseJson))
        {
            return null;
        }

        return JsonSerializer.Deserialize<ProductResponse>(responseJson, _jsonOptions);
    }
}
