using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using LearnWebAPI.Models;

namespace LearnWebAPI.Services;

/// <summary>
/// שירות הזדהות והרשמה מול https://fake.jsonmockapi.com:
/// שומר את ה-JWT Token ב-SecureStorage דרך ITokenStorageService ומוחק אותו בהתנתקות.
/// </summary>
public class AuthApiService : IAuthApiService
{
    private readonly HttpClient _httpClient;
    private readonly ITokenStorageService _tokenStorage;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

    public string? CurrentToken { get; private set; }

    public AuthApiService(ITokenStorageService tokenStorage)
    {
        _tokenStorage = tokenStorage;
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(APIConfig.BaseUrl)
        };
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public AuthApiService(HttpClient httpClient, ITokenStorageService tokenStorage)
    {
        _httpClient = httpClient;
        _tokenStorage = tokenStorage;
        if (_httpClient.BaseAddress == null)
        {
            _httpClient.BaseAddress = new Uri(APIConfig.BaseUrl);
        }
    }

    public async Task<AuthLoginResult> LoginAsync(string email, string password)
    {
        LoginRequest payload = new LoginRequest
        {
            Email = email.Trim(),
            Password = password
        };

        string json = JsonSerializer.Serialize(payload, _jsonOptions);
        using StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage response = await _httpClient.PostAsync("auth/login", content);
        string rawJson = await response.Content.ReadAsStringAsync();

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            Logout();
            return new AuthLoginResult(
                false,
                (int)response.StatusCode,
                null,
                rawJson,
                "שגיאה 401: אימייל או סיסמה שגויים (לדוגמה: user@example.com / Password123).");
        }

        if (!response.IsSuccessStatusCode)
        {
            Logout();
            return new AuthLoginResult(
                false,
                (int)response.StatusCode,
                null,
                rawJson,
                $"ההתחברות נכשלה (HTTP {(int)response.StatusCode}).");
        }

        LoginResponse? loginResponse = JsonSerializer.Deserialize<LoginResponse>(rawJson, _jsonOptions);
        if (loginResponse == null || string.IsNullOrWhiteSpace(loginResponse.Token))
        {
            Logout();
            return new AuthLoginResult(
                false,
                (int)response.StatusCode,
                null,
                rawJson,
                "התקבלה תשובה מהשרת ללא אסימון JWT תקין.");
        }

        CurrentToken = loginResponse.Token;
        await _tokenStorage.SaveTokenAsync(loginResponse.Token);
        return new AuthLoginResult(true, (int)response.StatusCode, loginResponse, rawJson, string.Empty);
    }

    public async Task<AuthLoginResult> SimpleLoginAsync(string usernameOrEmail, string password)
    {
        LoginRequest payload = new LoginRequest
        {
            Email = usernameOrEmail.Trim(),
            Password = password
        };

        string json = JsonSerializer.Serialize(payload, _jsonOptions);
        using StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage response = await _httpClient.PostAsync("auth/login", content);
        string rawJson = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            return new AuthLoginResult(
                false,
                (int)response.StatusCode,
                null,
                rawJson,
                "התחברות פשוטה נכשלה: שם משתמש או סיסמה שגויים.");
        }

        LoginResponse? serverData = JsonSerializer.Deserialize<LoginResponse>(rawJson, _jsonOptions);
        LoginResponse simpleData = new LoginResponse
        {
            Status = "simple-login-ok",
            Token = string.Empty,
            ExpiresIn = 0,
            User = serverData?.User ?? new AuthUser { Id = 1, Name = usernameOrEmail.Trim(), Email = usernameOrEmail.Trim() }
        };

        Logout();
        return new AuthLoginResult(true, (int)response.StatusCode, simpleData, rawJson, string.Empty);
    }

    public async Task<AuthRegisterResult> RegisterAsync(RegisterRequest request)
    {
        string json = JsonSerializer.Serialize(request, _jsonOptions);
        using StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage response = await _httpClient.PostAsync("users", content);
        string rawJson = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            return new AuthRegisterResult(
                false,
                (int)response.StatusCode,
                null,
                rawJson,
                $"יצירת החשבון נכשלה (HTTP {(int)response.StatusCode}).");
        }

        RegisterResponse? created = JsonSerializer.Deserialize<RegisterResponse>(rawJson, _jsonOptions);
        return new AuthRegisterResult(true, (int)response.StatusCode, created, rawJson, string.Empty);
    }

    public async Task<string?> GetStoredTokenAsync()
    {
        if (!string.IsNullOrWhiteSpace(CurrentToken))
        {
            return CurrentToken;
        }

        CurrentToken = await _tokenStorage.GetTokenAsync();
        return CurrentToken;
    }

    public void Logout()
    {
        CurrentToken = null;
        _tokenStorage.ClearToken();
    }
}
