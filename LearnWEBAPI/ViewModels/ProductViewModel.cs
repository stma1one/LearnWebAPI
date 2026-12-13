using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using LearnWebAPI.Models;
using LearnWebAPI.Services;

namespace LearnWebAPI.ViewModels;

/// <summary>
/// שלב 2 (stage-02-json-serialization): ViewModel נקי המפריד אחריות (Separation of Concerns).
/// אין כאן JsonSerializer ואין HttpClient — כל פעולות ה-JSON והדמיית השירות מתבצעות ב-MockProductApiService
/// המוזרק דרך הבנאי באמצעות Dependency Injection.
/// </summary>
public class ProductViewModel : BaseViewModel
{
    private readonly IProductApiService _productApiService;

    private int _productId = 1;
    private string _productName = "Wireless Bluetooth Headphones";
    private decimal _price = 129.99m;
    private string _currency = "USD";
    private string _newProductName = string.Empty;
    private string _newPriceText = string.Empty;
    private string _newCurrency = "USD";
    private string _jsonText = string.Empty;
    private string _responseText = "שלב 2: תרגול Serialize ו-Deserialize דרך MockProductApiService (ללא HttpClient).";
    private Product? _selectedProduct;

    private readonly Command _loadSampleProductCommand;
    private readonly Command _addLocalProductCommand;
    private readonly Command _clearFormCommand;
    private readonly Command<Product> _selectProductCommand;
    private readonly Command _serializeProductCommand;
    private readonly Command _deserializeProductCommand;
    private readonly Command _loadSampleJsonWithExtraFieldsCommand;

    public ProductViewModel(IProductApiService productApiService)
    {
        _productApiService = productApiService;
        Products = new ObservableCollection<Product>
        {
            new Product { Id = 1, ProductName = "Wireless Bluetooth Headphones", Price = 129.99m, Currency = "USD" },
            new Product { Id = 2, ProductName = "Mechanical Gaming Keyboard", Price = 89.50m, Currency = "USD" },
            new Product { Id = 3, ProductName = "Smart Fitness Watch", Price = 199.00m, Currency = "EUR" }
        };

        _loadSampleProductCommand = new Command(async () => await LoadSimulatedProductAsync(), CanLoadSampleProduct);
        _addLocalProductCommand = new Command(ExecuteAddLocalProduct, CanAddLocalProduct);
        _clearFormCommand = new Command(ExecuteClearForm);
        _selectProductCommand = new Command<Product>(ExecuteSelectProduct);
        _serializeProductCommand = new Command(ExecuteSerializeProduct, () => !IsLoading);
        _deserializeProductCommand = new Command(ExecuteDeserializeProduct, CanDeserializeProduct);
        _loadSampleJsonWithExtraFieldsCommand = new Command(ExecuteLoadSampleJsonWithExtraFields);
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

    public string JsonText
    {
        get => _jsonText;
        set
        {
            if (_jsonText == value) return;
            _jsonText = value;
            OnPropertyChanged();
            _deserializeProductCommand.ChangeCanExecute();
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
    public ICommand SerializeProductCommand => _serializeProductCommand;
    public ICommand DeserializeProductCommand => _deserializeProductCommand;
    public ICommand LoadSampleJsonWithExtraFieldsCommand => _loadSampleJsonWithExtraFieldsCommand;

    private bool CanLoadSampleProduct() => ProductId > 0 && !IsLoading;

    public async Task LoadSimulatedProductAsync()
    {
        if (!CanLoadSampleProduct()) return;

        IsLoading = true;
        RefreshCommands();
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;

        try
        {
            Product? product = await _productApiService.GetProductAsync(ProductId);
            if (product == null)
            {
                ErrorMessage = $"לא נמצא מוצר מדומה עם מזהה {ProductId}.";
                ResponseText = ErrorMessage;
                return;
            }

            ApplyProductToDisplay(product);
            JsonText = _productApiService.SerializeProduct(product);
            StatusMessage = $"המוצר #{product.Id} נטען דרך MockProductApiService (ללא HttpClient).";
            ResponseText = JsonText;
        }
        finally
        {
            IsLoading = false;
            RefreshCommands();
        }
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
        StatusMessage = $"המוצר '{product.ProductName}' נוסף לרשימה המקומית.";
        ResponseText = _productApiService.SerializeProduct(product);
        ExecuteClearForm();
    }

    private void ExecuteSerializeProduct()
    {
        ErrorMessage = string.Empty;
        var currentProduct = new Product
        {
            Id = ProductId,
            ProductName = ProductName,
            Price = Price,
            Currency = Currency
        };

        JsonText = _productApiService.SerializeProduct(currentProduct);
        StatusMessage = "ה-MockProductApiService ביצע Serialize של Product למחרוזת JSON (ללא בקשת רשת).";
        ResponseText = JsonText;
    }

    private bool CanDeserializeProduct() => !string.IsNullOrWhiteSpace(JsonText) && !IsLoading;

    private void ExecuteDeserializeProduct()
    {
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;

        try
        {
            Product? product = _productApiService.DeserializeProduct(JsonText);
            if (product == null)
            {
                ErrorMessage = "תוצאת ה-Deserialize היא null — לא ניתן היה לבנות אובייקט Product.";
                ResponseText = ErrorMessage;
                return;
            }

            ApplyProductToDisplay(product);
            StatusMessage = "ה-MockProductApiService ביצע Deserialize בהצלחה והחזיר אובייקט Product ל-ViewModel.";
            ResponseText = $"אובייקט Product נבנה מ-JSON: Id={product.Id}, ProductName={product.ProductName}, Price={product.Price}, Currency={product.Currency}";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"שגיאת JSON (טקסט פגום או טיפוס לא תואם): {ex.Message}";
            ResponseText = ErrorMessage;
        }
    }

    private void ExecuteLoadSampleJsonWithExtraFields()
    {
        ErrorMessage = string.Empty;
        JsonText = _productApiService.GetSampleJsonWithExtraFields();
        StatusMessage = "נטען JSON מדומה מה-MockProductApiService (כולל שדות נוספים שיושמטו ב-Deserialize).";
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

    private void RefreshCommands()
    {
        _loadSampleProductCommand.ChangeCanExecute();
        _addLocalProductCommand.ChangeCanExecute();
        _serializeProductCommand.ChangeCanExecute();
        _deserializeProductCommand.ChangeCanExecute();
    }
}
