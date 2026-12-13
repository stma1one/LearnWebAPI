using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using LearnWebAPI.Models;

namespace LearnWebAPI.ViewModels;

/// <summary>
/// שלב 1 (main): ViewModel בסיסי לניהול תצוגת מוצרים בזיכרון המקומי בלבד (ללא Services וללא WebAPI).
/// בשלבים הבאים נוסיף סריאליזציה ל-JSON (שלב 2) וחיבור מלא ל-WebAPI דרך ProductApiService (שלבים 3-5).
/// </summary>
public class ProductViewModel : BaseViewModel
{
    private int _productId = 1;
    private string _productName = "Wireless Bluetooth Headphones";
    private decimal _price = 129.99m;
    private string _currency = "USD";
    private string _newProductName = string.Empty;
    private string _newPriceText = string.Empty;
    private string _newCurrency = "USD";
    private string _responseText = "שלב 1: תצוגת נתונים מקומיים (ללא חיבור לשרת).";
    private Product? _selectedProduct;

    private readonly Command _loadSampleProductCommand;
    private readonly Command _addLocalProductCommand;
    private readonly Command _clearFormCommand;
    private readonly Command<Product> _selectProductCommand;

    public ProductViewModel()
    {
        Products = new ObservableCollection<Product>
        {
            new Product { Id = 1, ProductName = "Wireless Bluetooth Headphones", Price = 129.99m, Currency = "USD" },
            new Product { Id = 2, ProductName = "Mechanical Gaming Keyboard", Price = 89.50m, Currency = "USD" },
            new Product { Id = 3, ProductName = "Smart Fitness Watch", Price = 199.00m, Currency = "EUR" }
        };

        _loadSampleProductCommand = new Command(ExecuteLoadSampleProduct, CanLoadSampleProduct);
        _addLocalProductCommand = new Command(ExecuteAddLocalProduct, CanAddLocalProduct);
        _clearFormCommand = new Command(ExecuteClearForm);
        _selectProductCommand = new Command<Product>(ExecuteSelectProduct);
    }

    public ObservableCollection<Product> Products { get; }

    public int ProductId
    {
        get => _productId;
        set
        {
            if (_productId == value) return;
            _productId = value;
            OnPropertyChanged();
            _loadSampleProductCommand.ChangeCanExecute();
        }
    }

    public string ProductName
    {
        get => _productName;
        set
        {
            if (_productName == value) return;
            _productName = value;
            OnPropertyChanged();
        }
    }

    public decimal Price
    {
        get => _price;
        set
        {
            if (_price == value) return;
            _price = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(PriceText));
        }
    }

    public string Currency
    {
        get => _currency;
        set
        {
            if (_currency == value) return;
            _currency = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(PriceText));
        }
    }

    /// <summary>
    /// מציג את המחיר יחד עם המטבע מתוך נתוני המוצר (ולא מניח שהמחיר בשקלים).
    /// </summary>
    public string PriceText => $"{Price.ToString("0.00", CultureInfo.InvariantCulture)} {Currency}";

    public string NewProductName
    {
        get => _newProductName;
        set
        {
            if (_newProductName == value) return;
            _newProductName = value;
            OnPropertyChanged();
            _addLocalProductCommand.ChangeCanExecute();
        }
    }

    public string NewPriceText
    {
        get => _newPriceText;
        set
        {
            if (_newPriceText == value) return;
            _newPriceText = value;
            OnPropertyChanged();
            _addLocalProductCommand.ChangeCanExecute();
        }
    }

    public string NewCurrency
    {
        get => _newCurrency;
        set
        {
            if (_newCurrency == value) return;
            _newCurrency = value;
            OnPropertyChanged();
            _addLocalProductCommand.ChangeCanExecute();
        }
    }

    public string ResponseText
    {
        get => _responseText;
        set
        {
            if (_responseText == value) return;
            _responseText = value;
            OnPropertyChanged();
        }
    }

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set
        {
            if (_selectedProduct == value) return;
            _selectedProduct = value;
            OnPropertyChanged();
        }
    }

    public ICommand LoadSampleProductCommand => _loadSampleProductCommand;
    public ICommand AddLocalProductCommand => _addLocalProductCommand;
    public ICommand ClearFormCommand => _clearFormCommand;
    public ICommand SelectProductCommand => _selectProductCommand;

    private bool CanLoadSampleProduct() => ProductId > 0 && !IsLoading;

    private void ExecuteLoadSampleProduct()
    {
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;

        var product = Products.FirstOrDefault(p => p.Id == ProductId);
        if (product == null)
        {
            ErrorMessage = $"לא נמצא מוצר מקומי עם מזהה {ProductId}.";
            ResponseText = ErrorMessage;
            return;
        }

        ApplyProductToDisplay(product);
        StatusMessage = $"המוצר #{product.Id} נטען מהרשימה המקומית.";
        ResponseText = $"מוצר מקומי: Id={product.Id}, ProductName={product.ProductName}, Price={product.Price}, Currency={product.Currency}";
    }

    private bool CanAddLocalProduct()
    {
        if (IsLoading) return false;
        if (string.IsNullOrWhiteSpace(NewProductName)) return false;
        if (string.IsNullOrWhiteSpace(NewCurrency)) return false;
        return decimal.TryParse(NewPriceText, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsedPrice)
               && parsedPrice > 0;
    }

    private void ExecuteAddLocalProduct()
    {
        ErrorMessage = string.Empty;

        if (!decimal.TryParse(NewPriceText, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsedPrice)
            || parsedPrice <= 0)
        {
            ErrorMessage = "יש להזין מחיר חיובי תקין.";
            return;
        }

        var nextId = Products.Count == 0 ? 1 : Products.Max(p => p.Id) + 1;
        var product = new Product
        {
            Id = nextId,
            ProductName = NewProductName.Trim(),
            Price = parsedPrice,
            Currency = NewCurrency.Trim().ToUpperInvariant()
        };

        Products.Add(product);
        ApplyProductToDisplay(product);
        StatusMessage = $"המוצר '{product.ProductName}' נוסף לרשימה המקומית (שלב 1 - ללא שרת).";
        ResponseText = $"נוצר מוצר מקומי #{product.Id}: {product.ProductName} ({PriceText})";
        ExecuteClearForm();
    }

    private void ExecuteSelectProduct(Product? product)
    {
        if (product == null) return;
        ErrorMessage = string.Empty;
        ApplyProductToDisplay(product);
        StatusMessage = $"נבחר מוצר #{product.Id} מהרשימה.";
    }

    private void ExecuteClearForm()
    {
        NewProductName = string.Empty;
        NewPriceText = string.Empty;
        NewCurrency = "USD";
    }

    private void ApplyProductToDisplay(Product product)
    {
        SelectedProduct = product;
        ProductId = product.Id;
        ProductName = product.ProductName;
        Price = product.Price;
        Currency = product.Currency;
    }
}
