using System.Net;
using System.Text;
using LearnWebAPI.Services;
using Xunit;

namespace LearnWebAPI.Tests;

internal sealed class InMemoryTokenStorageService : ITokenStorageService
{
    public string? StoredToken { get; private set; }

    public Task SaveTokenAsync(string token)
    {
        StoredToken = token;
        return Task.CompletedTask;
    }

    public Task<string?> GetTokenAsync() => Task.FromResult(StoredToken);

    public void ClearToken() => StoredToken = null;
}

public class AuthApiServiceTests
{
    private sealed class MockAuthHttpHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;
        public HttpRequestMessage? LastRequest { get; private set; }
        public string? LastRequestBody { get; private set; }

        public MockAuthHttpHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        {
            _responder = responder;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequest = request;
            if (request.Content != null)
            {
                LastRequestBody = await request.Content.ReadAsStringAsync(cancellationToken);
            }
            return _responder(request);
        }
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_SavesTokenInStorageAndSetsCurrentToken()
    {
        MockAuthHttpHandler handler = new MockAuthHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                "{\"status\":\"success\",\"token\":\"mock.jwt.token\",\"expires_in\":3600,\"user\":{\"id\":1,\"name\":\"Mock User\",\"email\":\"user@example.com\"}}",
                Encoding.UTF8,
                "application/json")
        });

        InMemoryTokenStorageService storage = new InMemoryTokenStorageService();
        AuthApiService service = new AuthApiService(new HttpClient(handler) { BaseAddress = new Uri(APIConfig.BaseUrl) }, storage);
        AuthLoginResult result = await service.LoginAsync("user@example.com", "Password123");

        Assert.True(result.IsSuccess);
        Assert.Equal("mock.jwt.token", result.Data?.Token);
        Assert.Equal(3600, result.Data?.ExpiresIn);
        Assert.Equal("mock.jwt.token", service.CurrentToken);
        Assert.Equal("mock.jwt.token", storage.StoredToken);

        service.Logout();
        Assert.Null(service.CurrentToken);
        Assert.Null(storage.StoredToken);
    }

    [Fact]
    public async Task LoginAsync_Unauthorized401_ReturnsFailureAndClearsToken()
    {
        MockAuthHttpHandler handler = new MockAuthHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.Unauthorized)
        {
            Content = new StringContent("{\"success\":false,\"message\":\"Invalid credentials\"}", Encoding.UTF8, "application/json")
        });

        InMemoryTokenStorageService storage = new InMemoryTokenStorageService();
        await storage.SaveTokenAsync("old.token");

        AuthApiService service = new AuthApiService(new HttpClient(handler) { BaseAddress = new Uri(APIConfig.BaseUrl) }, storage);
        AuthLoginResult result = await service.LoginAsync("wrong@example.com", "bad");

        Assert.False(result.IsSuccess);
        Assert.Equal(401, result.StatusCode);
        Assert.Null(service.CurrentToken);
        Assert.Null(storage.StoredToken);
    }
}
