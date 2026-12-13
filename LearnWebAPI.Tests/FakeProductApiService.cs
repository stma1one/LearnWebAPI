using System.Text.Json;
using LearnWebAPI.Models;
using LearnWebAPI.Services;

namespace LearnWebAPI.Tests;

internal sealed class FakeDialogService : IDialogService
{
    public bool ConfirmResult { get; set; } = true;
    public int ConfirmCallCount { get; private set; }

    public Task<bool> ConfirmAsync(string title, string message, string accept, string cancel)
    {
        ConfirmCallCount++;
        return Task.FromResult(ConfirmResult);
    }
}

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

    public string UpdateResponseJson { get; set; } =
        "{\"id\":1,\"productName\":\"Updated Headphones\",\"price\":149.99,\"currency\":\"USD\"}";

    public string DeleteResponseJson { get; set; } =
        "{\"message\":\"Deleted Successfully\"}";

    public Exception? ExceptionToThrow { get; set; }
    public int DeleteCallCount { get; private set; }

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

    public Task<string> UpdateProductAsync(int id, Product product)
    {
        if (ExceptionToThrow != null) throw ExceptionToThrow;
        return Task.FromResult(UpdateResponseJson);
    }

    public Task<string> DeleteProductAsync(int id)
    {
        DeleteCallCount++;
        if (ExceptionToThrow != null) throw ExceptionToThrow;
        return Task.FromResult(DeleteResponseJson);
    }

    public ProductResponse? ParseProductResponse(string responseJson)
    {
        return JsonSerializer.Deserialize<ProductResponse>(responseJson, _jsonOptions);
    }
}
