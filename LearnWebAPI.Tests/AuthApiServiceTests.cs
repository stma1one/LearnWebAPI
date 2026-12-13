using System.Net;
using System.Text;
using LearnWebAPI.Services;
using Xunit;

namespace LearnWebAPI.Tests;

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
    public async Task LoginAsync_ValidCredentials_MapsSnakeCaseExpiresInAndStoresToken()
    {
        var handler = new MockAuthHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                "{\"status\":\"success\",\"token\":\"mock.jwt.token\",\"expires_in\":3600,\"user\":{\"id\":1,\"name\":\"Mock User\",\"email\":\"user@example.com\"}}",
                Encoding.UTF8,
                "application/json")
        });

        var service = new AuthApiService(new HttpClient(handler) { BaseAddress = new Uri(APIConfig.BaseUrl) });
        var result = await service.LoginAsync("user@example.com", "Password123");

        Assert.True(result.IsSuccess);
        Assert.Equal(200, result.StatusCode);
        Assert.NotNull(result.Data);
        Assert.Equal("mock.jwt.token", result.Data.Token);
        Assert.Equal(3600, result.Data.ExpiresIn);
        Assert.Equal("Mock User", result.Data.User?.Name);
        Assert.Equal("mock.jwt.token", service.CurrentToken);
        Assert.Contains("\"email\":\"user@example.com\"", handler.LastRequestBody);
        Assert.Equal("https://fake.jsonmockapi.com/auth/login", handler.LastRequest?.RequestUri?.ToString());
    }

    [Fact]
    public async Task LoginAsync_Unauthorized401_ReturnsFailureAndClearsToken()
    {
        var handler = new MockAuthHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.Unauthorized)
        {
            Content = new StringContent("{\"success\":false,\"message\":\"Invalid credentials\"}", Encoding.UTF8, "application/json")
        });

        var service = new AuthApiService(new HttpClient(handler) { BaseAddress = new Uri(APIConfig.BaseUrl) });
        var result = await service.LoginAsync("wrong@example.com", "bad");

        Assert.False(result.IsSuccess);
        Assert.Equal(401, result.StatusCode);
        Assert.Null(service.CurrentToken);
        Assert.Contains("401", result.ErrorMessage);
    }
}
