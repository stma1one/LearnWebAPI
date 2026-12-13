using System.Net.Http.Headers;
using System.Text.Json;
using LearnWebAPI.Models;

namespace LearnWebAPI.Services;

/// <summary>
/// שירות התקשורת מול JSONMockAPI.
/// יוצר HttpClient פעם אחת בבנאי (ונרשם כ-Singleton ב-DI) ומשתמש ב-JsonSerializerDefaults.Web.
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

    /// <summary>
    /// בנאי עזר לבדיקות יחידה עם HttpClient מדומה (Mock HttpMessageHandler).
    /// </summary>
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
        // שלב 1: שליחת בקשת GET אסינכרונית לשרת
        HttpResponseMessage response = await _httpClient.GetAsync($"products/{id}");

        // שלב 2: אימות שקוד המצב מציין הצלחה (2xx), אחרת נזרקת חריגה
        response.EnsureSuccessStatusCode();

        // שלב 3: קריאת גוף התשובה כמחרוזת JSON והמרה לאובייקט Product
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
}
