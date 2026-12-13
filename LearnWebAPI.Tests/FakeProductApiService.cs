using LearnWebAPI.Models;
using LearnWebAPI.Services;

namespace LearnWebAPI.Tests;

internal sealed class FakeProductApiService : IProductApiService
{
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
}
