using LearnWebAPI.ViewModels;
using Xunit;

namespace LearnWebAPI.Tests;

public class JsonSerializationTests
{
    [Fact]
    public void SerializeProductCommand_ProducesCamelCaseJson()
    {
        var vm = new ProductViewModel(new FakeProductApiService(), new FakeDialogService())
        {
            ProductId = 7,
            ProductName = "Studio Headphones",
            Price = 249.90m,
            Currency = "USD"
        };

        vm.SerializeProductCommand.Execute(null);

        Assert.Contains("\"productName\"", vm.JsonText);
        Assert.False(vm.HasError);
    }

    [Fact]
    public void DeserializeProductCommand_IgnoresExtraFieldsAndMatchesCaseInsensitive()
    {
        var vm = new ProductViewModel(new FakeProductApiService(), new FakeDialogService())
        {
            JsonText = "{\"id\":1,\"productName\":\"Wireless Bluetooth Headphones\",\"description\":\"Extra\",\"price\":129.99,\"stock\":120,\"currency\":\"USD\"}"
        };

        vm.DeserializeProductCommand.Execute(null);

        Assert.False(vm.HasError);
        Assert.Equal("Wireless Bluetooth Headphones", vm.ProductName);
        Assert.Equal("129.99 USD", vm.PriceText);
    }
}
