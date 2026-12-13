using LearnWebAPI.Models;

namespace LearnWebAPI.Services;

public record AuthLoginResult(
    bool IsSuccess,
    int StatusCode,
    LoginResponse? Data,
    string RawJson,
    string ErrorMessage);

public interface IAuthApiService
{
    string? CurrentToken { get; }
    Task<AuthLoginResult> LoginAsync(string email, string password);
    void Logout();
}
