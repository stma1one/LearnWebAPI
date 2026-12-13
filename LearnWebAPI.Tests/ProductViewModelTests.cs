using LearnWebAPI.ViewModels;
using Xunit;

namespace LearnWebAPI.Tests;

public class ProductViewModelTests
{
    [Fact]
    public void PriceText_FormatsPriceWithProductCurrency()
    {
        var vm = new ProductViewModel
        {
            Price = 149.5m,
            Currency = "EUR"
        };

        Assert.Equal("149.50 EUR", vm.PriceText);
    }

    [Fact]
    public void LoadSampleProductCommand_ValidId_UpdatesProductNameAndPriceText()
    {
        var vm = new ProductViewModel { ProductId = 2 };

        vm.LoadSampleProductCommand.Execute(null);

        Assert.Equal("Mechanical Gaming Keyboard", vm.ProductName);
        Assert.Equal("89.50 USD", vm.PriceText);
        Assert.False(vm.HasError);
    }

    [Fact]
    public void LoadSampleProductCommand_MissingId_SetsErrorMessage()
    {
        var vm = new ProductViewModel { ProductId = 999 };

        vm.LoadSampleProductCommand.Execute(null);

        Assert.True(vm.HasError);
        Assert.Contains("999", vm.ErrorMessage);
    }

    [Fact]
    public void AddLocalProductCommand_CanExecute_ValidatesInputs()
    {
        var vm = new ProductViewModel();

        Assert.False(vm.AddLocalProductCommand.CanExecute(null));

        vm.NewProductName = "USB-C Hub";
        vm.NewPriceText = "45.90";
        vm.NewCurrency = "USD";

        Assert.True(vm.AddLocalProductCommand.CanExecute(null));

        var initialCount = vm.Products.Count;
        vm.AddLocalProductCommand.Execute(null);

        Assert.Equal(initialCount + 1, vm.Products.Count);
        Assert.Equal("USB-C Hub", vm.ProductName);
        Assert.Equal("45.90 USD", vm.PriceText);
    }

    [Fact]
    public void ProductName_Setter_RaisesPropertyChanged()
    {
        var vm = new ProductViewModel();
        var raised = new List<string?>();
        vm.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        vm.ProductName = "New Studio Mic";

        Assert.Contains(nameof(ProductViewModel.ProductName), raised);
    }
}
