using System.Net;
using LearnWebAPI.ViewModels;
using Xunit;

namespace LearnWebAPI.Tests;

public class ProductViewModelTests
{
    [Fact]
    public void PriceText_FormatsPriceWithProductCurrency()
    {
        var vm = new ProductViewModel(new FakeProductApiService(), new FakeDialogService())
        {
            Price = 149.5m,
            Currency = "EUR"
        };

        Assert.Equal("149.50 EUR", vm.PriceText);
    }

    [Fact]
    public async Task UpdateProductAsync_Success_UpdatesDisplayAndMatchingListItem()
    {
        var vm = new ProductViewModel(new FakeProductApiService(), new FakeDialogService());
        await vm.LoadProductsListAsync();

        vm.ProductId = 1;
        vm.NewProductName = "Updated Headphones";
        vm.NewPriceText = "149.99";
        vm.NewCurrency = "USD";

        await vm.UpdateProductAsync();

        Assert.False(vm.IsLoading);
        Assert.False(vm.HasError);
        Assert.Equal("Updated Headphones", vm.ProductName);
        Assert.Equal("149.99 USD", vm.PriceText);
        Assert.Equal("Updated Headphones", vm.Products[0].ProductName);
    }

    [Fact]
    public async Task DeleteProductAsync_WhenUserCancels_DoesNotCallApiOrModifyList()
    {
        var api = new FakeProductApiService();
        var dialog = new FakeDialogService { ConfirmResult = false };
        var vm = new ProductViewModel(api, dialog);
        await vm.LoadProductsListAsync();
        int initialCount = vm.Products.Count;

        await vm.DeleteProductAsync(vm.Products[0]);

        Assert.Equal(1, dialog.ConfirmCallCount);
        Assert.Equal(0, api.DeleteCallCount);
        Assert.Equal(initialCount, vm.Products.Count);
    }

    [Fact]
    public async Task DeleteProductAsync_WhenConfirmedAndSucceeds_RemovesItemFromList()
    {
        var api = new FakeProductApiService();
        var dialog = new FakeDialogService { ConfirmResult = true };
        var vm = new ProductViewModel(api, dialog);
        await vm.LoadProductsListAsync();

        await vm.DeleteProductAsync(vm.Products[0]);

        Assert.Equal(1, api.DeleteCallCount);
        Assert.Single(vm.Products);
        Assert.Contains("Deleted Successfully", vm.ResponseText);
    }

    [Fact]
    public async Task DeleteProductAsync_WhenServerReturns404_KeepsListUnchangedAndSetsError()
    {
        var api = new FakeProductApiService();
        var dialog = new FakeDialogService { ConfirmResult = true };
        var vm = new ProductViewModel(api, dialog);
        await vm.LoadProductsListAsync();
        int initialCount = vm.Products.Count;

        api.ExceptionToThrow = new HttpRequestException("Not Found", null, HttpStatusCode.NotFound);
        await vm.DeleteProductAsync(vm.Products[0]);

        Assert.False(vm.IsLoading);
        Assert.True(vm.HasError);
        Assert.Contains("404", vm.ErrorMessage);
        Assert.Equal(initialCount, vm.Products.Count);
    }
}
