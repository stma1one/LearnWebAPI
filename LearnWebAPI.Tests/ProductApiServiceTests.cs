using System.Net;
using System.Text;
using LearnWebAPI.Models;
using LearnWebAPI.Services;
using Xunit;

namespace LearnWebAPI.Tests;

public class ProductApiServiceTests
{
    private sealed class MockHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;
        public HttpRequestMessage? LastRequest { get; private set; }
        public string? LastRequestBody { get; private set; }

        public MockHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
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
        Assert.Equal("Wireless Bluetooth Headphones", product.ProductName);
        Assert.Equal(129.99m, product.Price);
        Assert.Equal("https://fake.jsonmockapi.com/products/1", handler.LastRequest?.RequestUri?.ToString());
    }

    [Fact]
    public async Task CreateProductAsync_SendsJsonBodyAndReturnsRawResponse()
    {
        var handler = new MockHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.Created)
        {
            Content = new StringContent(
                "{\"id\":0,\"productName\":\"Smart Watch\",\"price\":299.9,\"currency\":\"USD\"}",
                Encoding.UTF8,
                "application/json")
        });

        var client = new HttpClient(handler) { BaseAddress = new Uri(APIConfig.BaseUrl) };
        var service = new ProductApiService(client);

        var raw = await service.CreateProductAsync(new Product
        {
            ProductName = "Smart Watch",
            Price = 299.90m,
            Currency = "USD"
        });

        Assert.Equal(HttpMethod.Post, handler.LastRequest?.Method);
        Assert.Equal("https://fake.jsonmockapi.com/products", handler.LastRequest?.RequestUri?.ToString());
        Assert.Contains("\"productName\":\"Smart Watch\"", handler.LastRequestBody);
        Assert.Contains("Smart Watch", raw);

        var parsed = service.ParseProductResponse(raw);
        Assert.NotNull(parsed);
        Assert.Equal("Smart Watch", parsed.ProductName);
        Assert.Equal(299.9m, parsed.Price);
    }

    [Fact]
    public async Task CreateProductAsync_ServerError500_ThrowsHttpRequestException()
    {
        var handler = new MockHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));
        var client = new HttpClient(handler) { BaseAddress = new Uri(APIConfig.BaseUrl) };
        var service = new ProductApiService(client);

        await Assert.ThrowsAsync<HttpRequestException>(() => service.CreateProductAsync(new Product { ProductName = "Test", Price = 10 }));
    }
}
