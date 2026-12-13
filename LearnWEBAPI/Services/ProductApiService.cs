using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using LearnWebAPI.Models;

namespace LearnWebAPI.Services;

/// <summary>
/// שירות התקשורת מול JSONMockAPI (שלב 4: GET ו-POST עם StringContent ו-ProductResponse).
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

    /// <summary>
    /// שולח מוצר חדש באמצעות HTTP POST לנתיב products.
    /// מחזיר את גוף התשובה כמחרוזת JSON כדי שניתן יהיה לבחון אותו ב-ResponseText
    /// ולהמיר אותו למחלקת ProductResponse.
    /// </summary>
    public async Task<string> CreateProductAsync(Product product)
    {
        // שלב 1: המרת האובייקט לטקסט JSON (Serialize)
        string json = JsonSerializer.Serialize(product, _jsonOptions);

        // שלב 2: הכנת גוף הבקשה עם קידוד UTF-8 וסוג תוכן application/json
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        // שלב 3: שליחת בקשת POST אסינכרונית לשרת
        HttpResponseMessage response = await _httpClient.PostAsync("products", content);

        // שלב 4: אימות הצלחה וקריאת גוף התשובה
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
