using System.Windows.Input;
using LearnWebAPI.Models;
using LearnWebAPI.Services;

namespace LearnWebAPI.ViewModels;

/// <summary>
/// שלב 7 (stage-07-image-upload): ViewModel למסך בחירה והעלאה של תמונה לשרת (MultipartFormDataContent).
/// </summary>
public class ImageUploadViewModel : BaseViewModel
{
    private readonly IImageUploadService _imageUploadService;

    private ImageSelection? _selectedImage;
    private ImageSource? _previewImage;
    private string _fileName = "לא נבחרה תמונה";
    private string _fileSizeText = "0 KB";
    private string _description = "תמונת מוצר לדוגמה מהאפליקציה";
    private string _responseText = "שלב 7: בחרו תמונה (או טענו תמונת דוגמה) ולחצו על 'שלח תמונה לשרת'.";

    private readonly Command _pickImageCommand;
    private readonly Command _loadSampleImageCommand;
    private readonly Command _uploadImageCommand;

    public ImageUploadViewModel(IImageUploadService imageUploadService)
    {
        _imageUploadService = imageUploadService;

        _pickImageCommand = new Command(async () => await PickImageAsync(), () => !IsLoading);
        _loadSampleImageCommand = new Command(async () => await LoadSampleImageAsync(), () => !IsLoading);
        _uploadImageCommand = new Command(async () => await UploadImageAsync(), CanUploadImage);
    }

    public ImageSource? PreviewImage
    {
        get => _previewImage;
        set
        {
            if (_previewImage == value) return;
            _previewImage = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HasImage));
        }
    }

    public bool HasImage => _selectedImage != null;

    public string FileName
    {
        get => _fileName;
        set
        {
            if (_fileName == value) return;
            _fileName = value;
            OnPropertyChanged();
        }
    }

    public string FileSizeText
    {
        get => _fileSizeText;
        set
        {
            if (_fileSizeText == value) return;
            _fileSizeText = value;
            OnPropertyChanged();
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            if (_description == value) return;
            _description = value;
            OnPropertyChanged();
            _uploadImageCommand.ChangeCanExecute();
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

    public ICommand PickImageCommand => _pickImageCommand;
    public ICommand LoadSampleImageCommand => _loadSampleImageCommand;
    public ICommand UploadImageCommand => _uploadImageCommand;

    private bool CanUploadImage() =>
        !IsLoading &&
        _selectedImage != null &&
        !string.IsNullOrWhiteSpace(Description);

    public async Task PickImageAsync()
    {
        if (IsLoading) return;

        IsLoading = true;
        RefreshCommands();
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;

        try
        {
            ImageSelection? selection = await _imageUploadService.PickImageFromDeviceAsync();
            if (selection == null)
            {
                StatusMessage = "בחירת התמונה בוטלה.";
                return;
            }

            ApplySelection(selection);
            StatusMessage = $"נבחרה תמונה מהמכשיר: {selection.FileName}";
        }
        catch (PermissionException)
        {
            ErrorMessage = "אין הרשאת גישה לתמונות במכשיר.";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"שגיאה בבחירת התמונה: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
            RefreshCommands();
        }
    }

    public async Task LoadSampleImageAsync()
    {
        if (IsLoading) return;

        IsLoading = true;
        RefreshCommands();
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;

        try
        {
            ImageSelection selection = await _imageUploadService.LoadSampleImageAsync();
            ApplySelection(selection);
            StatusMessage = $"נטענה תמונת דוגמה מוכנה לשליחה ({selection.FileName}).";
        }
        finally
        {
            IsLoading = false;
            RefreshCommands();
        }
    }

    public async Task UploadImageAsync()
    {
        if (!CanUploadImage() || _selectedImage == null) return;

        IsLoading = true;
        RefreshCommands();
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;

        try
        {
            ImageUploadResult result = await _imageUploadService.UploadImageAsync(_selectedImage, Description);
            ResponseText = result.RawJson;

            if (!result.IsSuccess)
            {
                ErrorMessage = result.ErrorMessage;
                return;
            }

            StatusMessage = $"התמונה '{_selectedImage.FileName}' נשלחה בהצלחה לשרת (HTTP {result.StatusCode})!";
        }
        catch (HttpRequestException ex)
        {
            ErrorMessage = $"שגיאת תקשורת בהעלאת התמונה: {ex.Message}";
            ResponseText = ErrorMessage;
        }
        finally
        {
            IsLoading = false;
            RefreshCommands();
        }
    }

    private void ApplySelection(ImageSelection selection)
    {
        _selectedImage = selection;
        FileName = selection.FileName;
        FileSizeText = $"{selection.Bytes.Length / 1024.0:0.1} KB ({selection.ContentType})";
        PreviewImage = ImageSource.FromStream(() => new MemoryStream(selection.Bytes));
        OnPropertyChanged(nameof(HasImage));
        _uploadImageCommand.ChangeCanExecute();
    }

    private void RefreshCommands()
    {
        _pickImageCommand.ChangeCanExecute();
        _loadSampleImageCommand.ChangeCanExecute();
        _uploadImageCommand.ChangeCanExecute();
    }
}
