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
                "{\"id\":1,\"productName\":\"Wireless Bluetooth Headphones\",\"price\":129.99,\"currency\":\"USD\"}",
                Encoding.UTF8,
                "application/json")
        });

        InMemoryTokenStorageService storage = new InMemoryTokenStorageService();
        await storage.SaveTokenAsync("jwt.stored.123");
        ProductApiService service = new ProductApiService(new HttpClient(handler) { BaseAddress = new Uri(APIConfig.BaseUrl) }, storage);
        var product = await service.GetProductAsync(1);

        Assert.NotNull(product);
        Assert.Equal("Wireless Bluetooth Headphones", product.ProductName);
        Assert.Equal("https://fake.jsonmockapi.com/products/1", handler.LastRequest?.RequestUri?.ToString());
        Assert.Equal("Bearer", handler.LastRequest?.Headers.Authorization?.Scheme);
        Assert.Equal("jwt.stored.123", handler.LastRequest?.Headers.Authorization?.Parameter);
    }

    [Fact]
    public async Task CreateProductAsync_SendsPostWithJsonBody()
    {
        var handler = new MockHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.Created)
        {
            Content = new StringContent("{\"id\":0,\"productName\":\"Smart Watch\",\"price\":299.9,\"currency\":\"USD\"}", Encoding.UTF8, "application/json")
        });

        var service = new ProductApiService(new HttpClient(handler) { BaseAddress = new Uri(APIConfig.BaseUrl) }, new InMemoryTokenStorageService());
        var raw = await service.CreateProductAsync(new Product { ProductName = "Smart Watch", Price = 299.90m, Currency = "USD" });

        Assert.Equal(HttpMethod.Post, handler.LastRequest?.Method);
        Assert.Contains("\"productName\":\"Smart Watch\"", handler.LastRequestBody);
        Assert.Contains("Smart Watch", raw);
    }

    [Fact]
    public async Task UpdateProductAsync_SendsPutWithIdInUrlAndFullProductBody()
    {
        var handler = new MockHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"id\":1,\"productName\":\"Updated Headphones\",\"price\":149.99,\"currency\":\"USD\"}", Encoding.UTF8, "application/json")
        });

        var service = new ProductApiService(new HttpClient(handler) { BaseAddress = new Uri(APIConfig.BaseUrl) }, new InMemoryTokenStorageService());
        var raw = await service.UpdateProductAsync(1, new Product { Id = 1, ProductName = "Updated Headphones", Price = 149.99m, Currency = "USD" });

        Assert.Equal(HttpMethod.Put, handler.LastRequest?.Method);
        Assert.Equal("https://fake.jsonmockapi.com/products/1", handler.LastRequest?.RequestUri?.ToString());
        Assert.Contains("\"productName\":\"Updated Headphones\"", handler.LastRequestBody);
        Assert.Contains("Updated Headphones", raw);
    }

    [Fact]
    public async Task DeleteProductAsync_SendsDeleteWithoutBodyAndReturnsSuccessMessage()
    {
        var handler = new MockHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"message\":\"Deleted Successfully\"}", Encoding.UTF8, "application/json")
        });

        var service = new ProductApiService(new HttpClient(handler) { BaseAddress = new Uri(APIConfig.BaseUrl) }, new InMemoryTokenStorageService());
        var raw = await service.DeleteProductAsync(1);

        Assert.Equal(HttpMethod.Delete, handler.LastRequest?.Method);
        Assert.Equal("https://fake.jsonmockapi.com/products/1", handler.LastRequest?.RequestUri?.ToString());
        Assert.Null(handler.LastRequest?.Content);
        Assert.Contains("Deleted Successfully", raw);
    }
}
