using LearnWebAPI.Models;
using LearnWebAPI.Services;
using LearnWebAPI.ViewModels;
using Xunit;

namespace LearnWebAPI.Tests;

public class LoginViewModelTests
{
    private sealed class FakeAuthApiService : IAuthApiService
    {
        public string? CurrentToken { get; private set; }
        public AuthLoginResult ResultToReturn { get; set; } = new(
            true,
            200,
            new LoginResponse
            {
                Status = "success",
                Token = "jwt.token.123",
                ExpiresIn = 3600,
                User = new AuthUser { Id = 1, Name = "Mock User", Email = "user@example.com" }
            },
            "{\"status\":\"success\",\"token\":\"jwt.token.123\",\"expires_in\":3600}",
            string.Empty);

        public Task<AuthLoginResult> LoginAsync(string email, string password)
        {
            CurrentToken = ResultToReturn.IsSuccess ? ResultToReturn.Data?.Token : null;
            return Task.FromResult(ResultToReturn);
        }

        public Task<AuthLoginResult> SimpleLoginAsync(string usernameOrEmail, string password) =>
            Task.FromResult(ResultToReturn);

        public Task<AuthRegisterResult> RegisterAsync(RegisterRequest request) =>
            Task.FromResult(new AuthRegisterResult(true, 201, new RegisterResponse { Id = 1, Name = request.Name, Email = request.Email }, "{}", string.Empty));

        public Task<string?> GetStoredTokenAsync() => Task.FromResult(CurrentToken);

        public void Logout() => CurrentToken = null;
    }

    [Fact]
    public async Task LoginAsync_Success_UpdatesTokenUserAndExpiresIn()
    {
        var vm = new LoginViewModel(new FakeAuthApiService());

        Assert.True(vm.LoginCommand.CanExecute(null));
        await vm.LoginAsync();

        Assert.True(vm.IsLoggedIn);
        Assert.Equal("Mock User", vm.UserName);
        Assert.Equal("jwt.token.123", vm.JwtToken);
        Assert.Contains("3600", vm.ExpiresInText);
        Assert.False(vm.HasError);
    }

    [Fact]
    public async Task LoginAsync_InvalidCredentials_SetsErrorMessage()
    {
        var fake = new FakeAuthApiService
        {
            ResultToReturn = new AuthLoginResult(false, 401, null, "{\"success\":false}", "שגיאה 401")
        };
        var vm = new LoginViewModel(fake);

        await vm.LoginAsync();

        Assert.False(vm.IsLoggedIn);
        Assert.True(vm.HasError);
        Assert.Contains("401", vm.ErrorMessage);
    }

    [Fact]
    public void LoginCommand_InvalidEmail_CannotExecute()
    {
        var vm = new LoginViewModel(new FakeAuthApiService()) { Email = "invalid-email" };
        Assert.False(vm.LoginCommand.CanExecute(null));
    }
}
