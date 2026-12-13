using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using LearnWebAPI.Models;

namespace LearnWebAPI.Services;

/// <summary>
/// שירות התחברות מול https://fake.jsonmockapi.com/auth/login.
/// מדגים שליחת LoginRequest, קבלת JWT Token, מיפוי expires_in עם [JsonPropertyName], וטיפול בקוד 401.
/// </summary>
public class AuthApiService : IAuthApiService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

    public string? CurrentToken { get; private set; }

    public AuthApiService()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(APIConfig.BaseUrl)
        };
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public AuthApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        if (_httpClient.BaseAddress == null)
        {
            _httpClient.BaseAddress = new Uri(APIConfig.BaseUrl);
        }
    }

    public async Task<AuthLoginResult> LoginAsync(string email, string password)
    {
        var payload = new LoginRequest
        {
            Email = email.Trim(),
            Password = password
        };

        string json = JsonSerializer.Serialize(payload, _jsonOptions);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage response = await _httpClient.PostAsync("auth/login", content);
        string rawJson = await response.Content.ReadAsStringAsync();

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            CurrentToken = null;
            return new AuthLoginResult(
                false,
                (int)response.StatusCode,
                null,
                rawJson,
                "שגיאה 401: אימייל או סיסמה שגויים (לדוגמה: user@example.com / Password123).");
        }

        if (!response.IsSuccessStatusCode)
        {
            CurrentToken = null;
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
            CurrentToken = null;
            return new AuthLoginResult(
                false,
                (int)response.StatusCode,
                null,
                rawJson,
                "התקבלה תשובה מהשרת ללא אסימון JWT תקין.");
        }

        CurrentToken = loginResponse.Token;
        return new AuthLoginResult(true, (int)response.StatusCode, loginResponse, rawJson, string.Empty);
    }

    public void Logout()
    {
        CurrentToken = null;
    }
}
