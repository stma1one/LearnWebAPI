using System.Net;
using System.Text;
using LearnWebAPI.Models;
using LearnWebAPI.Services;
using LearnWebAPI.ViewModels;
using Xunit;

namespace LearnWebAPI.Tests;

public class ImageUploadTests
{
    private sealed class MockUploadHttpHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;
        public HttpRequestMessage? LastRequest { get; private set; }
        public string? LastContentType { get; private set; }
        public string? LastBodyText { get; private set; }

        public MockUploadHttpHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        {
            _responder = responder;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequest = request;
            LastContentType = request.Content?.Headers.ContentType?.ToString();
            if (request.Content != null)
            {
                LastBodyText = await request.Content.ReadAsStringAsync(cancellationToken);
            }
            return _responder(request);
        }
    }

    private sealed class FakeImageUploadService : IImageUploadService
    {
        public bool ShouldSucceed { get; set; } = true;

        public Task<ImageSelection?> PickImageFromDeviceAsync() =>
            Task.FromResult<ImageSelection?>(new ImageSelection("photo.jpg", "image/jpeg", new byte[] { 1, 2, 3, 4 }));

        public Task<ImageSelection> LoadSampleImageAsync() =>
            Task.FromResult(new ImageSelection("dotnet_bot.png", "image/png", new byte[] { 10, 20, 30, 40 }));

        public Task<ImageUploadResult> UploadImageAsync(ImageSelection image, string description)
        {
            if (!ShouldSucceed)
            {
                return Task.FromResult(new ImageUploadResult(false, 500, null, "Server Error", "העלאה נכשלה (500)"));
            }

            return Task.FromResult(new ImageUploadResult(
                true,
                200,
                new ImageUploadResponse { Url = APIConfig.ImageUploadUrl, Origin = "127.0.0.1" },
                "{\"url\":\"https://httpbin.org/post\"}",
                string.Empty));
        }
    }

    [Fact]
    public async Task ImageUploadService_UploadImageAsync_SendsMultipartFormDataWithFileAndDescription()
    {
        var handler = new MockUploadHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"url\":\"https://httpbin.org/post\",\"origin\":\"127.0.0.1\"}", Encoding.UTF8, "application/json")
        });

        var service = new ImageUploadService(new HttpClient(handler));
        var sample = new ImageSelection("test.png", "image/png", new byte[] { 137, 80, 78, 71 });

        var result = await service.UploadImageAsync(sample, "Product photo");

        Assert.True(result.IsSuccess);
        Assert.Equal(200, result.StatusCode);
        Assert.StartsWith("multipart/form-data", handler.LastContentType);
        Assert.Contains("filename=test.png", handler.LastBodyText);
        Assert.Contains("Product photo", handler.LastBodyText);
    }

    [Fact]
    public async Task ImageUploadViewModel_CannotUploadBeforeSelectingImage_AndSucceedsAfterLoadSample()
    {
        var vm = new ImageUploadViewModel(new FakeImageUploadService());

        Assert.False(vm.UploadImageCommand.CanExecute(null));

        await vm.LoadSampleImageAsync();
        Assert.True(vm.HasImage);
        Assert.Equal("dotnet_bot.png", vm.FileName);
        Assert.True(vm.UploadImageCommand.CanExecute(null));

        await vm.UploadImageAsync();
        Assert.False(vm.IsLoading);
        Assert.False(vm.HasError);
        Assert.Contains("httpbin.org/post", vm.ResponseText);
    }

    [Fact]
    public async Task ImageUploadViewModel_ServerError_SetsErrorMessage()
    {
        var vm = new ImageUploadViewModel(new FakeImageUploadService { ShouldSucceed = false });
        await vm.LoadSampleImageAsync();

        await vm.UploadImageAsync();

        Assert.False(vm.IsLoading);
        Assert.True(vm.HasError);
        Assert.Contains("500", vm.ErrorMessage);
    }
}
