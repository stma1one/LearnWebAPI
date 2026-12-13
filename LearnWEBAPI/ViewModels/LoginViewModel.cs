using System.Windows.Input;
using LearnWebAPI.Services;

namespace LearnWebAPI.ViewModels;

/// <summary>
/// שלב 6 (stage-06-auth-login): ViewModel למסך התחברות מול https://fake.jsonmockapi.com/auth/login.
/// מממש Vanilla C# MVVM עם CanExecute, חיווי IsLoading והצגת JWT Token ופרטי המשתמש.
/// </summary>
public class LoginViewModel : BaseViewModel
{
    private readonly IAuthApiService _authApiService;

    private string _email = "user@example.com";
    private string _password = "Password123";
    private bool _isLoggedIn;
    private string _userName = string.Empty;
    private string _userEmail = string.Empty;
    private string _jwtToken = string.Empty;
    private string _expiresInText = string.Empty;
    private string _responseText = "שלב 6: הזינו פרטי התחברות ולחצו על 'התחבר (POST auth/login)'.";

    private readonly Command _loginCommand;
    private readonly Command _simpleLoginCommand;
    private readonly Command _fillDemoCredentialsCommand;
    private readonly Command _logoutCommand;

    public LoginViewModel(IAuthApiService authApiService)
    {
        _authApiService = authApiService;

        _loginCommand = new Command(async () => await LoginAsync(), CanLogin);
        _simpleLoginCommand = new Command(async () => await SimpleLoginAsync(), CanLogin);
        _fillDemoCredentialsCommand = new Command(ExecuteFillDemoCredentials);
        _logoutCommand = new Command(ExecuteLogout, () => IsLoggedIn && !IsLoading);
    }

    public string Email
    {
        get => _email;
        set
        {
            if (_email == value) return;
            _email = value;
            OnPropertyChanged();
            _loginCommand.ChangeCanExecute();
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
            _loginCommand.ChangeCanExecute();
        }
    }

    public bool IsLoggedIn
    {
        get => _isLoggedIn;
        set
        {
            if (_isLoggedIn == value) return;
            _isLoggedIn = value;
            OnPropertyChanged();
            _logoutCommand.ChangeCanExecute();
        }
    }

    public string UserName
    {
        get => _userName;
        set
        {
            if (_userName == value) return;
            _userName = value;
            OnPropertyChanged();
        }
    }

    public string UserEmail
    {
        get => _userEmail;
        set
        {
            if (_userEmail == value) return;
            _userEmail = value;
            OnPropertyChanged();
        }
    }

    public string JwtToken
    {
        get => _jwtToken;
        set
        {
            if (_jwtToken == value) return;
            _jwtToken = value;
            OnPropertyChanged();
        }
    }

    public string ExpiresInText
    {
        get => _expiresInText;
        set
        {
            if (_expiresInText == value) return;
            _expiresInText = value;
            OnPropertyChanged();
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

    public ICommand LoginCommand => _loginCommand;
    public ICommand SimpleLoginCommand => _simpleLoginCommand;
    public ICommand FillDemoCredentialsCommand => _fillDemoCredentialsCommand;
    public ICommand LogoutCommand => _logoutCommand;

    private bool CanLogin() =>
        !IsLoading &&
        !string.IsNullOrWhiteSpace(Email) &&
        Email.Contains('@') &&
        !string.IsNullOrWhiteSpace(Password);

    public async Task LoginAsync()
    {
        if (!CanLogin()) return;

        IsLoading = true;
        RefreshCommands();
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;

        try
        {
            AuthLoginResult result = await _authApiService.LoginAsync(Email, Password);
            ResponseText = result.RawJson;

            if (!result.IsSuccess || result.Data == null)
            {
                IsLoggedIn = false;
                JwtToken = string.Empty;
                UserName = string.Empty;
                UserEmail = string.Empty;
                ExpiresInText = string.Empty;
                ErrorMessage = result.ErrorMessage;
                return;
            }

            IsLoggedIn = true;
            JwtToken = result.Data.Token;
            UserName = result.Data.User?.Name ?? string.Empty;
            UserEmail = result.Data.User?.Email ?? Email;
            ExpiresInText = $"{result.Data.ExpiresIn} שניות (מופה באמצעות [JsonPropertyName(\"expires_in\")])";
            StatusMessage = $"התחברות הצליחה (HTTP {result.StatusCode})! התקבל JWT Token עבור {UserName}.";
        }
        catch (HttpRequestException ex)
        {
            IsLoggedIn = false;
            ErrorMessage = $"שגיאת רשת בהתחברות: {ex.Message}";
            ResponseText = ErrorMessage;
        }
        finally
        {
            IsLoading = false;
            RefreshCommands();
        }
    }

    public async Task SimpleLoginAsync()
    {
        if (!CanLogin()) return;

        IsLoading = true;
        RefreshCommands();
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;

        try
        {
            AuthLoginResult result = await _authApiService.SimpleLoginAsync(Email, Password);
            ResponseText = result.RawJson;

            if (!result.IsSuccess || result.Data == null)
            {
                IsLoggedIn = false;
                ErrorMessage = result.ErrorMessage;
                return;
            }

            IsLoggedIn = true;
            JwtToken = "(התחברות פשוטה — ללא JWT Token)";
            UserName = result.Data.User?.Name ?? string.Empty;
            UserEmail = result.Data.User?.Email ?? Email;
            ExpiresInText = "ללא תוקף Token (אימות פשוט בלבד)";
            StatusMessage = $"התחברות פשוטה הצליחה עבור {UserName} (ללא JWT).";
        }
        catch (HttpRequestException ex)
        {
            IsLoggedIn = false;
            ErrorMessage = $"שגיאת רשת בהתחברות פשוטה: {ex.Message}";
            ResponseText = ErrorMessage;
        }
        finally
        {
            IsLoading = false;
            RefreshCommands();
        }
    }

    private void ExecuteFillDemoCredentials()
    {
        Email = "user@example.com";
        Password = "Password123";
        ErrorMessage = string.Empty;
        StatusMessage = "מולאו פרטי הבדיקה הרשמיים של JSONMockAPI.";
    }

    private void ExecuteLogout()
    {
        _authApiService.Logout();
        IsLoggedIn = false;
        JwtToken = string.Empty;
        UserName = string.Empty;
        UserEmail = string.Empty;
        ExpiresInText = string.Empty;
        ErrorMessage = string.Empty;
        StatusMessage = "התנתקת מהמערכת ואסימון ה-JWT נמחק מהזיכרון.";
        ResponseText = "Logged out.";
    }

    private void RefreshCommands()
    {
        _loginCommand.ChangeCanExecute();
        _simpleLoginCommand.ChangeCanExecute();
        _logoutCommand.ChangeCanExecute();
    }
}
