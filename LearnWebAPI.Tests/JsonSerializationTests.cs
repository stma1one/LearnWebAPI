using System.Text.Json;
using LearnWebAPI.Models;
using LearnWebAPI.Services;
using LearnWebAPI.ViewModels;
using Xunit;

namespace LearnWebAPI.Tests;

public class JsonSerializationTests
{
    [Fact]
    public void MockProductApiService_SerializeProduct_UsesJsonPropertyName()
    {
        var service = new MockProductApiService();
        string json = service.SerializeProduct(new Product
        {
            Id = 7,
            ProductName = "Studio Headphones",
            Price = 249.90m,
            Currency = "USD"
        });

        Assert.Contains("\"productName\"", json);
        Assert.Contains("\"Studio Headphones\"", json);
        Assert.Contains("\"price\"", json);
        Assert.Contains("\"currency\"", json);
    }

    [Fact]
    public void MockProductApiService_DeserializeProduct_IgnoresExtraFields()
    {
        var service = new MockProductApiService();
        var product = service.DeserializeProduct(service.GetSampleJsonWithExtraFields());

        Assert.NotNull(product);
        Assert.Equal(1, product.Id);
        Assert.Equal("Wireless Bluetooth Headphones", product.ProductName);
        Assert.Equal(129.99m, product.Price);
        Assert.Equal("USD", product.Currency);
    }

    [Fact]
    public void MockProductApiService_DeserializeMalformedJson_ThrowsJsonException()
    {
        var service = new MockProductApiService();
        Assert.Throws<JsonException>(() =>
            service.DeserializeProduct("{ \"productName\": \"Broken\", \"price\": \"not-a-number\" }"));
    }

    [Fact]
    public void ProductViewModel_DelegatesSerializationToService()
    {
        var vm = new ProductViewModel(new MockProductApiService());
        vm.LoadSampleJsonWithExtraFieldsCommand.Execute(null);
        vm.DeserializeProductCommand.Execute(null);

        Assert.False(vm.HasError);
        Assert.Equal("Wireless Bluetooth Headphones", vm.ProductName);
    }
}
