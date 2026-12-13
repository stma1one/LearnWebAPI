using LearnWebAPI.Services;
using LearnWebAPI.ViewModels;
using Xunit;

namespace LearnWebAPI.Tests;

public class ProductViewModelTests
{
    [Fact]
    public void PriceText_FormatsPriceWithProductCurrency()
    {
        var vm = new ProductViewModel(new MockProductApiService())
        {
            Price = 149.5m,
            Currency = "EUR"
        };

        Assert.Equal("149.50 EUR", vm.PriceText);
    }

    [Fact]
    public async Task LoadSimulatedProductAsync_ValidId_UpdatesProductNameAndPriceText()
    {
        var vm = new ProductViewModel(new MockProductApiService()) { ProductId = 2 };

        await vm.LoadSimulatedProductAsync();

        Assert.Equal("Mechanical Gaming Keyboard", vm.ProductName);
        Assert.Equal("89.50 USD", vm.PriceText);
        Assert.False(vm.HasError);
    }

    [Fact]
    public async Task LoadSimulatedProductAsync_MissingId_SetsErrorMessage()
    {
        var vm = new ProductViewModel(new MockProductApiService()) { ProductId = 999 };

        await vm.LoadSimulatedProductAsync();

        Assert.True(vm.HasError);
        Assert.Contains("999", vm.ErrorMessage);
    }

    [Fact]
    public void AddLocalProductCommand_CanExecute_ValidatesInputs()
    {
        var vm = new ProductViewModel(new MockProductApiService());
        Assert.False(vm.AddLocalProductCommand.CanExecute(null));

        vm.NewProductName = "USB-C Hub";
        vm.NewPriceText = "45.90";
        vm.NewCurrency = "USD";

        Assert.True(vm.AddLocalProductCommand.CanExecute(null));
        int initialCount = vm.Products.Count;
        vm.AddLocalProductCommand.Execute(null);

        Assert.Equal(initialCount + 1, vm.Products.Count);
        Assert.Equal("USB-C Hub", vm.ProductName);
    }
}
