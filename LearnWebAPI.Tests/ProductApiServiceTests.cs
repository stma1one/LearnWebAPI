using System.Net;
using System.Text;
using LearnWebAPI.Services;
using Xunit;

namespace LearnWebAPI.Tests;

public class ProductApiServiceTests
{
    private sealed class MockHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;
        public HttpRequestMessage? LastRequest { get; private set; }

        public MockHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        {
            _responder = responder;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequest = request;
            return Task.FromResult(_responder(request));
        }
    }

    [Fact]
    public async Task GetProductAsync_ValidResponse_DeserializesProduct()
    {
        var handler = new MockHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                "{\"id\":1,\"productName\":\"Wireless Bluetooth Headphones\",\"price\":129.99,\"currency\":\"USD\",\"stock\":120}",
                Encoding.UTF8,
                "application/json")
        });

        var client = new HttpClient(handler) { BaseAddress = new Uri(APIConfig.BaseUrl) };
        var service = new ProductApiService(client);

        var product = await service.GetProductAsync(1);

        Assert.NotNull(product);
        Assert.Equal(1, product.Id);
        Assert.Equal("Wireless Bluetooth Headphones", product.ProductName);
        Assert.Equal(129.99m, product.Price);
        Assert.Equal("USD", product.Currency);
        Assert.Equal("https://fake.jsonmockapi.com/products/1", handler.LastRequest?.RequestUri?.ToString());
    }

    [Fact]
    public async Task GetProductsAsync_ValidResponse_ReturnsList()
    {
        var handler = new MockHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                "[{\"id\":1,\"productName\":\"Item A\",\"price\":10,\"currency\":\"USD\"},{\"id\":2,\"productName\":\"Item B\",\"price\":20,\"currency\":\"EUR\"}]",
                Encoding.UTF8,
                "application/json")
        });

        var client = new HttpClient(handler) { BaseAddress = new Uri(APIConfig.BaseUrl) };
        var service = new ProductApiService(client);

        var list = await service.GetProductsAsync(10);

        Assert.Equal(2, list.Count);
        Assert.Equal("https://fake.jsonmockapi.com/products?length=10", handler.LastRequest?.RequestUri?.ToString());
    }

    [Fact]
    public async Task GetProductAsync_NotFound_ThrowsHttpRequestException()
    {
        var handler = new MockHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound));
        var client = new HttpClient(handler) { BaseAddress = new Uri(APIConfig.BaseUrl) };
        var service = new ProductApiService(client);

        await Assert.ThrowsAsync<HttpRequestException>(() => service.GetProductAsync(999));
    }
}
