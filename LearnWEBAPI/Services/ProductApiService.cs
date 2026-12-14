using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using LearnWebAPI.Models;

namespace LearnWebAPI.Services;

/// <summary>
/// שירות התקשורת המלא מול JSONMockAPI (GET, POST, PUT, DELETE).
/// לפני כל בקשה, השירות שולף את ה-JWT Token מ-SecureStorage (דרך ITokenStorageService)
/// ומצרף אותו בכותרת Authorization: Bearer &lt;token&gt;.
/// </summary>
public class ProductApiService : IProductApiService
{
    private readonly HttpClient _httpClient;
    private readonly ITokenStorageService _tokenStorage;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

    public ProductApiService(ITokenStorageService tokenStorage)
    {
        _tokenStorage = tokenStorage;
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(APIConfig.BaseUrl)
        };
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public ProductApiService(HttpClient httpClient, ITokenStorageService tokenStorage)
    {
        _httpClient = httpClient;
        _tokenStorage = tokenStorage;
        if (_httpClient.BaseAddress == null)
        {
            _httpClient.BaseAddress = new Uri(APIConfig.BaseUrl);
        }
    }

    /// <summary>
    /// שולף את ה-JWT Token מהאחסון המאובטח (SecureStorage) ומצרף אותו ככותרת Authorization: Bearer.
    /// </summary>
    private async Task AttachAuthorizationHeaderAsync()
    {
        string? token = await _tokenStorage.GetTokenAsync();
        if (!string.IsNullOrWhiteSpace(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        else
        {
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }
    }

    public async Task<Product?> GetProductAsync(int id)
    {
        await AttachAuthorizationHeaderAsync();
        HttpResponseMessage response = await _httpClient.GetAsync($"products/{id}");
        response.EnsureSuccessStatusCode();

        string json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<Product>(json, _jsonOptions);
    }

    public async Task<List<Product>> GetProductsAsync(int length = 10)
    {
        await AttachAuthorizationHeaderAsync();
        HttpResponseMessage response = await _httpClient.GetAsync($"products?length={length}");
        response.EnsureSuccessStatusCode();

        string json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<Product>>(json, _jsonOptions) ?? new List<Product>();
    }

    public async Task<string> CreateProductAsync(Product product)
    {
        await AttachAuthorizationHeaderAsync();
        string json = JsonSerializer.Serialize(product, _jsonOptions);
        using StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage response = await _httpClient.PostAsync("products", content);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    public async Task<string> UpdateProductAsync(int id, Product product)
    {
        await AttachAuthorizationHeaderAsync();
        string json = JsonSerializer.Serialize(product, _jsonOptions);
        using StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage response = await _httpClient.PutAsync($"products/{id}", content);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    public async Task<string> DeleteProductAsync(int id)
    {
        await AttachAuthorizationHeaderAsync();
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
