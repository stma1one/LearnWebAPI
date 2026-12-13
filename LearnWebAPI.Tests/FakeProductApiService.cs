using System.Text.Json;
using LearnWebAPI.Models;
using LearnWebAPI.Services;

namespace LearnWebAPI.Tests;

internal sealed class FakeProductApiService : IProductApiService
{
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

    public Product? ProductToReturn { get; set; } = new Product
    {
        Id = 1,
        ProductName = "Wireless Bluetooth Headphones",
        Price = 129.99m,
        Currency = "USD"
    };

    public List<Product> ProductsToReturn { get; set; } = new()
    {
        new Product { Id = 1, ProductName = "Wireless Bluetooth Headphones", Price = 129.99m, Currency = "USD" },
        new Product { Id = 2, ProductName = "Mechanical Gaming Keyboard", Price = 89.50m, Currency = "USD" }
    };

    public string CreateResponseJson { get; set; } =
        "{\"id\":101,\"productName\":\"Smart Watch\",\"price\":299.90,\"currency\":\"USD\"}";

    public Exception? ExceptionToThrow { get; set; }

    public Task<Product?> GetProductAsync(int id)
    {
        if (ExceptionToThrow != null) throw ExceptionToThrow;
        return Task.FromResult(ProductToReturn);
    }

    public Task<List<Product>> GetProductsAsync(int length = 10)
    {
        if (ExceptionToThrow != null) throw ExceptionToThrow;
        return Task.FromResult(ProductsToReturn);
    }

    public Task<string> CreateProductAsync(Product product)
    {
        if (ExceptionToThrow != null) throw ExceptionToThrow;
        return Task.FromResult(CreateResponseJson);
    }

    public ProductResponse? ParseProductResponse(string responseJson)
    {
        return JsonSerializer.Deserialize<ProductResponse>(responseJson, _jsonOptions);
    }
}
