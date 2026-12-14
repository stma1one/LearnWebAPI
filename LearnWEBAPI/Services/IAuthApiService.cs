using LearnWebAPI.Models;

namespace LearnWebAPI.Services;

public record AuthLoginResult(
    bool IsSuccess,
    int StatusCode,
    LoginResponse? Data,
    string RawJson,
    string ErrorMessage);

public record AuthRegisterResult(
    bool IsSuccess,
    int StatusCode,
    RegisterResponse? Data,
    string RawJson,
    string ErrorMessage);

public interface IAuthApiService
{
    string? CurrentToken { get; }
    Task<AuthLoginResult> LoginAsync(string email, string password);
    Task<AuthLoginResult> SimpleLoginAsync(string usernameOrEmail, string password);
    Task<AuthRegisterResult> RegisterAsync(RegisterRequest request);
    Task<string?> GetStoredTokenAsync();
    void Logout();
}
