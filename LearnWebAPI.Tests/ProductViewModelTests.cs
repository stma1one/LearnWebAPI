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
    public async Task LoadProductFromApiAsync_HttpError_SetsErrorMessageAndResetsIsLoading()
    {
        var fake = new FakeProductApiService { ExceptionToThrow = new HttpRequestException("404 Not Found") };
        var vm = new ProductViewModel(fake) { ProductId = 999 };

        await vm.LoadProductFromApiAsync();

        Assert.False(vm.IsLoading);
        Assert.True(vm.HasError);
        Assert.Contains("404", vm.ErrorMessage);
    }

    [Fact]
    public async Task LoadProductsListAsync_PopulatesProductsCollection()
    {
        var vm = new ProductViewModel(new FakeProductApiService());

        await vm.LoadProductsListAsync();

        Assert.False(vm.IsLoading);
        Assert.Equal(2, vm.Products.Count);
        Assert.Equal("Wireless Bluetooth Headphones", vm.ProductName);
    }

    [Fact]
    public void ProductName_Setter_RaisesPropertyChanged()
    {
        var vm = new ProductViewModel(new FakeProductApiService());
        var raised = new List<string?>();
        vm.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        vm.ProductName = "New Studio Mic";

        Assert.Contains(nameof(ProductViewModel.ProductName), raised);
    }
}
