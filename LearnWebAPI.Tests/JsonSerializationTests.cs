using LearnWebAPI.ViewModels;
using Xunit;

namespace LearnWebAPI.Tests;

public class JsonSerializationTests
{
    [Fact]
    public void SerializeProductCommand_ProducesCamelCaseJson()
    {
        var vm = new ProductViewModel
        {
            ProductId = 7,
            ProductName = "Studio Headphones",
            Price = 249.90m,
            Currency = "USD"
        };

        vm.SerializeProductCommand.Execute(null);

        Assert.Contains("\"productName\"", vm.JsonText);
        Assert.Contains("\"Studio Headphones\"", vm.JsonText);
        Assert.Contains("\"price\"", vm.JsonText);
        Assert.Contains("\"currency\"", vm.JsonText);
        Assert.False(vm.HasError);
    }

    [Fact]
    public void DeserializeProductCommand_IgnoresExtraFieldsAndMatchesCaseInsensitive()
    {
        var vm = new ProductViewModel();
        vm.LoadSampleJsonWithExtraFieldsCommand.Execute(null);

        Assert.True(vm.DeserializeProductCommand.CanExecute(null));
        vm.DeserializeProductCommand.Execute(null);

        Assert.False(vm.HasError);
        Assert.Equal(1, vm.ProductId);
        Assert.Equal("Wireless Bluetooth Headphones", vm.ProductName);
        Assert.Equal("129.99 USD", vm.PriceText);
    }

    [Fact]
    public void DeserializeProductCommand_MalformedJson_SetsErrorMessage()
    {
        var vm = new ProductViewModel
        {
            JsonText = "{ \"productName\": \"Broken\", \"price\": \"not-a-number\" }"
        };

        vm.DeserializeProductCommand.Execute(null);

        Assert.True(vm.HasError);
        Assert.Contains("JSON", vm.ErrorMessage);
    }

    [Fact]
    public void DeserializeProductCommand_EmptyJson_CannotExecute()
    {
        var vm = new ProductViewModel { JsonText = "   " };

        Assert.False(vm.DeserializeProductCommand.CanExecute(null));
    }
}
