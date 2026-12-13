using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.Json;
using System.Windows.Input;
using LearnWebAPI.Models;
using LearnWebAPI.Services;

namespace LearnWebAPI.ViewModels;

/// <summary>
/// שלב 5 (stage-05-http-put-delete): מוסיף עדכון מוצר (HTTP PUT) ומחיקת מוצר (HTTP DELETE)
/// כולל אישור משתמש לפני מחיקה ועדכון הרשימה והמסך רק לאחר הצלחת הבקשה בשרת.
/// </summary>
public class ProductViewModel : BaseViewModel
{
    private readonly IProductApiService _productApiService;
    private readonly IDialogService _dialogService;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private int _productId = 1;
    private string _productName = "לחצו על 'טען מוצר מהשרת'";
    private decimal _price;
    private string _currency = "USD";
    private string _newProductName = string.Empty;
    private string _newPriceText = string.Empty;
    private string _newCurrency = "USD";
    private string _jsonText = string.Empty;
    private string _responseText = "שלב 5: CRUD מלא מול https://fake.jsonmockapi.com (GET, POST, PUT, DELETE)";
    private Product? _selectedProduct;

    private readonly Command _loadProductFromApiCommand;
    private readonly Command _loadProductsListCommand;
    private readonly Command _createProductCommand;
    private readonly Command _updateProductCommand;
    private readonly Command<Product?> _deleteProductCommand;
    private readonly Command _clearFormCommand;
    private readonly Command<Product> _selectProductCommand;
    private readonly Command _serializeProductCommand;
    private readonly Command _deserializeProductCommand;

    public ProductViewModel(IProductApiService productApiService, IDialogService dialogService)
    {
        _productApiService = productApiService;
        _dialogService = dialogService;
        Products = new ObservableCollection<Product>();

        _loadProductFromApiCommand = new Command(async () => await LoadProductFromApiAsync(), CanLoadProductFromApi);
        _loadProductsListCommand = new Command(async () => await LoadProductsListAsync(), () => !IsLoading);
        _createProductCommand = new Command(async () => await CreateProductAsync(), CanCreateOrUpdateProduct);
        _updateProductCommand = new Command(async () => await UpdateProductAsync(), CanUpdateProduct);
        _deleteProductCommand = new Command<Product?>(async p => await DeleteProductAsync(p), CanDeleteProduct);
        _clearFormCommand = new Command(ExecuteClearForm);
        _selectProductCommand = new Command<Product>(ExecuteSelectProduct);
        _serializeProductCommand = new Command(ExecuteSerializeProduct, () => !IsLoading);
        _deserializeProductCommand = new Command(ExecuteDeserializeProduct, CanDeserializeProduct);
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
            RefreshCommands();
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
            RefreshCommands();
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
            RefreshCommands();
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
            RefreshCommands();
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

    public ICommand LoadProductFromApiCommand => _loadProductFromApiCommand;
    public ICommand LoadProductsListCommand => _loadProductsListCommand;
    public ICommand CreateProductCommand => _createProductCommand;
    public ICommand UpdateProductCommand => _updateProductCommand;
    public ICommand DeleteProductCommand => _deleteProductCommand;
    public ICommand ClearFormCommand => _clearFormCommand;
    public ICommand SelectProductCommand => _selectProductCommand;
    public ICommand SerializeProductCommand => _serializeProductCommand;
    public ICommand DeserializeProductCommand => _deserializeProductCommand;

    private bool CanLoadProductFromApi() => ProductId > 0 && !IsLoading;

    public async Task LoadProductFromApiAsync()
    {
        if (!CanLoadProductFromApi()) return;

        IsLoading = true;
        RefreshCommands();
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;

        try
        {
            Product? product = await _productApiService.GetProductAsync(ProductId);
            if (product == null)
            {
                ErrorMessage = $"השרת לא החזיר נתוני מוצר עבור מזהה {ProductId}.";
                ResponseText = ErrorMessage;
                return;
            }

            ApplyProductToDisplay(product);
            PopulateFormFromProduct(product);
            JsonText = JsonSerializer.Serialize(product, _jsonOptions);
            StatusMessage = $"המוצר #{product.Id} נטען בהצלחה מהשרת (GET products/{ProductId}).";
            ResponseText = JsonText;
        }
        catch (HttpRequestException ex)
        {
            ErrorMessage = FormatHttpError(ex);
            ResponseText = ErrorMessage;
        }
        catch (JsonException ex)
        {
            ErrorMessage = $"הגיעה תשובה אך לא ניתן להמיר אותה לאובייקט: {ex.Message}";
            ResponseText = ErrorMessage;
        }
        finally
        {
            IsLoading = false;
            RefreshCommands();
        }
    }

    public async Task LoadProductsListAsync()
    {
        if (IsLoading) return;

        IsLoading = true;
        RefreshCommands();
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;

        try
        {
            List<Product> list = await _productApiService.GetProductsAsync(10);
            Products.Clear();
            foreach (var item in list)
            {
                Products.Add(item);
            }

            if (Products.Count > 0)
            {
                ApplyProductToDisplay(Products[0]);
                PopulateFormFromProduct(Products[0]);
            }

            StatusMessage = $"נטענו {Products.Count} מוצרים מהשרת (GET products?length=10).";
            ResponseText = $"GET products?length=10 -> התקבלו {Products.Count} מוצרים.";
        }
        catch (HttpRequestException ex)
        {
            ErrorMessage = FormatHttpError(ex);
            ResponseText = ErrorMessage;
        }
        catch (JsonException ex)
        {
            ErrorMessage = $"שגיאה בפענוח רשימת ה-JSON: {ex.Message}";
            ResponseText = ErrorMessage;
        }
        finally
        {
            IsLoading = false;
            RefreshCommands();
        }
    }

    private bool CanCreateOrUpdateProduct()
    {
        if (IsLoading) return false;
        if (string.IsNullOrWhiteSpace(NewProductName)) return false;
        if (string.IsNullOrWhiteSpace(NewCurrency)) return false;
        return decimal.TryParse(NewPriceText, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsedPrice)
               && parsedPrice > 0;
    }

    private bool CanUpdateProduct() => ProductId > 0 && CanCreateOrUpdateProduct();

    private bool CanDeleteProduct(Product? product) => !IsLoading && (product != null || ProductId > 0);

    public async Task CreateProductAsync()
    {
        if (!CanCreateOrUpdateProduct()) return;
        if (!TryParseFormPrice(out var parsedPrice)) return;

        IsLoading = true;
        RefreshCommands();
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;

        try
        {
            var newProduct = new Product
            {
                ProductName = NewProductName.Trim(),
                Price = parsedPrice,
                Currency = NewCurrency.Trim().ToUpperInvariant()
            };

            string rawResponse = await _productApiService.CreateProductAsync(newProduct);
            ResponseText = rawResponse;

            ProductResponse? parsedResponse = _productApiService.ParseProductResponse(rawResponse);
            if (parsedResponse != null)
            {
                ProductId = parsedResponse.Id;
                ProductName = parsedResponse.ProductName;
                Price = parsedResponse.Price;
                Currency = string.IsNullOrWhiteSpace(parsedResponse.Currency) ? newProduct.Currency : parsedResponse.Currency;
            }

            StatusMessage = "בקשת POST הצליחה! (שירות התרגול מדמה יצירה ואינו שומר בקטלוג קבוע).";
            ExecuteClearForm();
        }
        catch (HttpRequestException ex)
        {
            ErrorMessage = FormatHttpError(ex);
            ResponseText = ErrorMessage;
        }
        catch (JsonException ex)
        {
            ErrorMessage = $"פענוח ProductResponse נכשל: {ex.Message}";
            ResponseText = ErrorMessage;
        }
        finally
        {
            IsLoading = false;
            RefreshCommands();
        }
    }

    /// <summary>
    /// מעדכן מוצר קיים באמצעות HTTP PUT.
    /// הנתונים במסך וברשימה מתעדכנים רק לאחר שהשרת החזיר הצלחה!
    /// </summary>
    public async Task UpdateProductAsync()
    {
        if (!CanUpdateProduct()) return;
        if (!TryParseFormPrice(out var parsedPrice)) return;

        IsLoading = true;
        RefreshCommands();
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;

        try
        {
            var updatedProduct = new Product
            {
                Id = ProductId,
                ProductName = NewProductName.Trim(),
                Price = parsedPrice,
                Currency = NewCurrency.Trim().ToUpperInvariant()
            };

            string rawResponse = await _productApiService.UpdateProductAsync(ProductId, updatedProduct);
            ResponseText = rawResponse;

            ProductResponse? parsedResponse = _productApiService.ParseProductResponse(rawResponse);
            var finalProduct = new Product
            {
                Id = ProductId,
                ProductName = parsedResponse?.ProductName ?? updatedProduct.ProductName,
                Price = parsedResponse != null && parsedResponse.Price > 0 ? parsedResponse.Price : updatedProduct.Price,
                Currency = !string.IsNullOrWhiteSpace(parsedResponse?.Currency) ? parsedResponse.Currency : updatedProduct.Currency
            };

            // מציגים את הנתונים החדשים ומעדכנים את הרשימה רק לאחר הצלחת השרת
            ApplyProductToDisplay(finalProduct);
            int index = Products.ToList().FindIndex(p => p.Id == finalProduct.Id);
            if (index >= 0)
            {
                Products[index] = finalProduct;
            }

            StatusMessage = $"בקשת PUT products/{ProductId} הצליחה והמסך עודכן (שירות התרגול מדמה עדכון).";
        }
        catch (HttpRequestException ex)
        {
            ErrorMessage = FormatHttpError(ex);
            ResponseText = ErrorMessage;
        }
        catch (JsonException ex)
        {
            ErrorMessage = $"פענוח תשובת ה-PUT נכשל: {ex.Message}";
            ResponseText = ErrorMessage;
        }
        finally
        {
            IsLoading = false;
            RefreshCommands();
        }
    }

    /// <summary>
    /// מוחק מוצר באמצעות HTTP DELETE לאחר אישור מפורש מהמשתמש.
    /// אם הבקשה נכשלת — הרשימה נשארת כפי שהיא!
    /// </summary>
    public async Task DeleteProductAsync(Product? target = null)
    {
        int idToDelete = target?.Id ?? ProductId;
        string nameToDelete = target?.ProductName ?? ProductName;
        if (idToDelete <= 0 || IsLoading) return;

        bool confirmed = await _dialogService.ConfirmAsync(
            "אישור מחיקה",
            $"האם למחוק את המוצר #{idToDelete} ({nameToDelete})?",
            "מחק",
            "ביטול");

        if (!confirmed)
        {
            StatusMessage = "המחיקה בוטלה על ידי המשתמש.";
            return;
        }

        IsLoading = true;
        RefreshCommands();
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;

        try
        {
            string rawResponse = await _productApiService.DeleteProductAsync(idToDelete);
            ResponseText = rawResponse;

            // מסירים מהרשימה רק אחרי שהשרת החזיר הצלחה
            var existing = Products.FirstOrDefault(p => p.Id == idToDelete);
            if (existing != null)
            {
                Products.Remove(existing);
            }

            StatusMessage = $"המוצר #{idToDelete} נמחק בהצלחה (DELETE products/{idToDelete}).";
        }
        catch (HttpRequestException ex)
        {
            ErrorMessage = FormatHttpError(ex);
            ResponseText = ErrorMessage;
        }
        finally
        {
            IsLoading = false;
            RefreshCommands();
        }
    }

    private bool TryParseFormPrice(out decimal parsedPrice)
    {
        if (decimal.TryParse(NewPriceText, NumberStyles.Number, CultureInfo.InvariantCulture, out parsedPrice)
            && parsedPrice > 0)
        {
            return true;
        }

        ErrorMessage = "יש להזין מחיר חיובי תקין.";
        return false;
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

        JsonText = JsonSerializer.Serialize(currentProduct, _jsonOptions);
        StatusMessage = "בוצעה סריאליזציה (Serialize) למחרוזת JSON.";
        ResponseText = JsonText;
    }

    private bool CanDeserializeProduct() => !string.IsNullOrWhiteSpace(JsonText) && !IsLoading;

    private void ExecuteDeserializeProduct()
    {
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;

        try
        {
            var product = JsonSerializer.Deserialize<Product>(JsonText, _jsonOptions);
            if (product == null)
            {
                ErrorMessage = "תוצאת ה-Deserialize היא null.";
                return;
            }

            ApplyProductToDisplay(product);
            StatusMessage = "בוצעה דה-סריאליזציה (Deserialize) בהצלחה!";
        }
        catch (JsonException ex)
        {
            ErrorMessage = $"שגיאת JSON: {ex.Message}";
        }
    }

    private void ExecuteSelectProduct(Product? product)
    {
        if (product == null) return;
        ErrorMessage = string.Empty;
        ApplyProductToDisplay(product);
        PopulateFormFromProduct(product);
        StatusMessage = $"נבחר מוצר #{product.Id} לעריכה או מחיקה.";
    }

    private void ExecuteClearForm()
    {
        NewProductName = string.Empty;
        NewPriceText = string.Empty;
        NewCurrency = "USD";
    }

    private void PopulateFormFromProduct(Product product)
    {
        NewProductName = product.ProductName;
        NewPriceText = product.Price.ToString("0.00", CultureInfo.InvariantCulture);
        NewCurrency = string.IsNullOrWhiteSpace(product.Currency) ? "USD" : product.Currency;
    }

    private void ApplyProductToDisplay(Product product)
    {
        SelectedProduct = product;
        ProductId = product.Id;
        ProductName = product.ProductName;
        Price = product.Price;
        Currency = string.IsNullOrWhiteSpace(product.Currency) ? "USD" : product.Currency;
    }

    private static string FormatHttpError(HttpRequestException ex)
    {
        if (ex.StatusCode.HasValue)
        {
            int code = (int)ex.StatusCode.Value;
            return code switch
            {
                401 => "שגיאה 401: חסרה הזדהות תקפה מול השרת.",
                404 => "שגיאה 404: המשאב המבוקש לא נמצא בשרת.",
                500 => "שגיאה 500: תקלה פנימית בצד השרת.",
                _ => $"שגיאת HTTP ({code}): {ex.Message}"
            };
        }

        return $"שגיאת תקשורת (בדקו חיבור אינטרנט): {ex.Message}";
    }

    private void RefreshCommands()
    {
        _loadProductFromApiCommand.ChangeCanExecute();
        _loadProductsListCommand.ChangeCanExecute();
        _createProductCommand.ChangeCanExecute();
        _updateProductCommand.ChangeCanExecute();
        _deleteProductCommand.ChangeCanExecute();
        _serializeProductCommand.ChangeCanExecute();
        _deserializeProductCommand.ChangeCanExecute();
    }
}
