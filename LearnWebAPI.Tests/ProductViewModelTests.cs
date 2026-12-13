using System.Net;
using LearnWebAPI.ViewModels;
using Xunit;

namespace LearnWebAPI.Tests;

public class ProductViewModelTests
{
    [Fact]
    public void PriceText_FormatsPriceWithProductCurrency()
    {
        var vm = new ProductViewModel(new FakeProductApiService())
        {
            Price = 149.5m,
            Currency = "EUR"
        };

        Assert.Equal("149.50 EUR", vm.PriceText);
    }

    [Fact]
    public async Task LoadProductFromApiAsync_Success_UpdatesDisplayAndResetsIsLoading()
    {
        var vm = new ProductViewModel(new FakeProductApiService()) { ProductId = 1 };

        await vm.LoadProductFromApiAsync();

        Assert.False(vm.IsLoading);
        Assert.False(vm.HasError);
        Assert.Equal("Wireless Bluetooth Headphones", vm.ProductName);
        Assert.Equal("129.99 USD", vm.PriceText);
    }

    [Fact]
    public async Task CreateProductAsync_ValidInput_UpdatesResponseTextAndDisplay()
    {
        var vm = new ProductViewModel(new FakeProductApiService())
        {
            NewProductName = "Smart Watch",
            NewPriceText = "299.90",
            NewCurrency = "USD"
        };

        Assert.True(vm.CreateProductCommand.CanExecute(null));
        await vm.CreateProductAsync();

        Assert.False(vm.IsLoading);
        Assert.False(vm.HasError);
        Assert.Contains("Smart Watch", vm.ResponseText);
        Assert.Equal("Smart Watch", vm.ProductName);
        Assert.Equal("299.90 USD", vm.PriceText);
    }

    [Fact]
    public async Task CreateProductAsync_Http500_SetsClearErrorAndResetsIsLoading()
    {
        var fake = new FakeProductApiService
        {
            ExceptionToThrow = new HttpRequestException("Server error", null, HttpStatusCode.InternalServerError)
        };
        var vm = new ProductViewModel(fake)
        {
            NewProductName = "Smart Watch",
            NewPriceText = "299.90",
            NewCurrency = "USD"
        };

        await vm.CreateProductAsync();

        Assert.False(vm.IsLoading);
        Assert.True(vm.HasError);
        Assert.Contains("500", vm.ErrorMessage);
    }

    [Fact]
    public void CreateProductCommand_InvalidInput_CannotExecute()
    {
        var vm = new ProductViewModel(new FakeProductApiService());

        Assert.False(vm.CreateProductCommand.CanExecute(null));

        vm.NewProductName = "Smart Watch";
        vm.NewPriceText = "-5";
        Assert.False(vm.CreateProductCommand.CanExecute(null));
    }
}
