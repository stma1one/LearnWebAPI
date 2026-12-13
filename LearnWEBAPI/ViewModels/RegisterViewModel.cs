using System.Windows.Input;
using LearnWebAPI.Models;
using LearnWebAPI.Services;

namespace LearnWebAPI.ViewModels;

/// <summary>
/// שלב 6 (stage-06-auth-login): ViewModel למסך יצירת חשבון חדש (RegisterPage) מול POST /users.
/// </summary>
public class RegisterViewModel : BaseViewModel
{
    private readonly IAuthApiService _authApiService;

    private string _fullName = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _confirmPassword = string.Empty;
    private string _createdUserSummary = string.Empty;
    private string _responseText = "שלב 6: מלאו פרטים ליצירת חשבון חדש (POST https://fake.jsonmockapi.com/users).";

    private readonly Command _registerCommand;
    private readonly Command _fillDemoUserCommand;
    private readonly Command _clearCommand;

    public RegisterViewModel(IAuthApiService authApiService)
    {
        _authApiService = authApiService;

        _registerCommand = new Command(async () => await RegisterAsync(), CanRegister);
        _fillDemoUserCommand = new Command(ExecuteFillDemoUser);
        _clearCommand = new Command(ExecuteClear);
    }

    public string FullName
    {
        get => _fullName;
        set
        {
            if (_fullName == value) return;
            _fullName = value;
            OnPropertyChanged();
            _registerCommand.ChangeCanExecute();
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            if (_email == value) return;
            _email = value;
            OnPropertyChanged();
            _registerCommand.ChangeCanExecute();
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (_password == value) return;
            _password = value;
            OnPropertyChanged();
            _registerCommand.ChangeCanExecute();
        }
    }

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set
        {
            if (_confirmPassword == value) return;
            _confirmPassword = value;
            OnPropertyChanged();
            _registerCommand.ChangeCanExecute();
        }
    }

    public string CreatedUserSummary
    {
        get => _createdUserSummary;
        set
        {
            if (_createdUserSummary == value) return;
            _createdUserSummary = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HasCreatedUser));
        }
    }

    public bool HasCreatedUser => !string.IsNullOrWhiteSpace(CreatedUserSummary);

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

    public ICommand RegisterCommand => _registerCommand;
    public ICommand FillDemoUserCommand => _fillDemoUserCommand;
    public ICommand ClearCommand => _clearCommand;

    private bool CanRegister() =>
        !IsLoading &&
        !string.IsNullOrWhiteSpace(FullName) &&
        !string.IsNullOrWhiteSpace(Email) &&
        Email.Contains('@') &&
        Password.Length >= 6 &&
        Password == ConfirmPassword;

    public async Task RegisterAsync()
    {
        if (!CanRegister()) return;

        IsLoading = true;
        _registerCommand.ChangeCanExecute();
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;
        CreatedUserSummary = string.Empty;

        try
        {
            var request = new RegisterRequest
            {
                Name = FullName.Trim(),
                Email = Email.Trim(),
                Password = Password
            };

            AuthRegisterResult result = await _authApiService.RegisterAsync(request);
            ResponseText = result.RawJson;

            if (!result.IsSuccess || result.Data == null)
            {
                ErrorMessage = result.ErrorMessage;
                return;
            }

            CreatedUserSummary = $"נוצר משתמש #{result.Data.Id} — {result.Data.Name} ({result.Data.Email})";
            StatusMessage = $"החשבון נוצר בהצלחה (HTTP {result.StatusCode})! שירות התרגול מדמה שמירה.";
        }
        catch (HttpRequestException ex)
        {
            ErrorMessage = $"שגיאת רשת ביצירת החשבון: {ex.Message}";
            ResponseText = ErrorMessage;
        }
        finally
        {
            IsLoading = false;
            _registerCommand.ChangeCanExecute();
        }
    }

    private void ExecuteFillDemoUser()
    {
        FullName = "Dana Cohen";
        Email = "dana@example.com";
        Password = "Password123";
        ConfirmPassword = "Password123";
        ErrorMessage = string.Empty;
        StatusMessage = "מולאו פרטי משתמש לדוגמה — לחצו על 'צור חשבון (POST users)'.";
    }

    private void ExecuteClear()
    {
        FullName = string.Empty;
        Email = string.Empty;
        Password = string.Empty;
        ConfirmPassword = string.Empty;
        CreatedUserSummary = string.Empty;
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;
    }
}
