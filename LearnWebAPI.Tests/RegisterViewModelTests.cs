using System.Net;
using System.Text;
using LearnWebAPI.Models;
using LearnWebAPI.Services;
using LearnWebAPI.ViewModels;
using Xunit;

namespace LearnWebAPI.Tests;

public class RegisterViewModelTests
{
    private sealed class FakeRegisterAuthService : IAuthApiService
    {
        public string? CurrentToken => null;

        public Task<AuthLoginResult> LoginAsync(string email, string password) =>
            Task.FromResult(new AuthLoginResult(false, 401, null, string.Empty, "Unused"));

        public Task<AuthLoginResult> SimpleLoginAsync(string usernameOrEmail, string password) =>
            Task.FromResult(new AuthLoginResult(false, 401, null, string.Empty, "Unused"));

        public Task<AuthRegisterResult> RegisterAsync(RegisterRequest request) =>
            Task.FromResult(new AuthRegisterResult(
                true,
                201,
                new RegisterResponse { Id = 69, Name = request.Name, Email = request.Email, Username = "dana.c" },
                "{\"id\":69,\"name\":\"Dana Cohen\",\"email\":\"dana@example.com\"}",
                string.Empty));

        public Task<string?> GetStoredTokenAsync() => Task.FromResult<string?>(null);

        public void Logout() { }
    }

    [Fact]
    public void RegisterCommand_MismatchedPasswords_CannotExecute()
    {
        var vm = new RegisterViewModel(new FakeRegisterAuthService())
        {
            FullName = "Dana Cohen",
            Email = "dana@example.com",
            Password = "Password123",
            ConfirmPassword = "DifferentPassword"
        };

        Assert.False(vm.RegisterCommand.CanExecute(null));
    }

    [Fact]
    public async Task RegisterAsync_ValidForm_SetsCreatedUserSummary()
    {
        var vm = new RegisterViewModel(new FakeRegisterAuthService());
        vm.FillDemoUserCommand.Execute(null);

        Assert.True(vm.RegisterCommand.CanExecute(null));
        await vm.RegisterAsync();

        Assert.True(vm.HasCreatedUser);
        Assert.Contains("Dana Cohen", vm.CreatedUserSummary);
        Assert.False(vm.HasError);
    }

    [Fact]
    public async Task AuthApiService_RegisterAsync_SendsPostUsersAndMaps201Response()
    {
        var handler = new SimpleMockHandler(_ => new HttpResponseMessage(HttpStatusCode.Created)
        {
            Content = new StringContent("{\"id\":69,\"name\":\"Dana Cohen\",\"email\":\"dana@example.com\",\"username\":\"dana.c\"}", Encoding.UTF8, "application/json")
        });

        var service = new AuthApiService(new HttpClient(handler) { BaseAddress = new Uri(APIConfig.BaseUrl) }, new InMemoryTokenStorageService());
        var result = await service.RegisterAsync(new RegisterRequest { Name = "Dana Cohen", Email = "dana@example.com", Password = "Password123" });

        Assert.True(result.IsSuccess);
        Assert.Equal(201, result.StatusCode);
        Assert.Equal(69, result.Data?.Id);
        Assert.Equal("https://fake.jsonmockapi.com/users", handler.LastUri);
    }

    private sealed class SimpleMockHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;
        public string? LastUri { get; private set; }
        public SimpleMockHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) => _responder = responder;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastUri = request.RequestUri?.ToString();
            return Task.FromResult(_responder(request));
        }
    }
}
