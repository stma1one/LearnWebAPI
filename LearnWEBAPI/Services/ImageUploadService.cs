using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using LearnWebAPI.Models;

namespace LearnWebAPI.Services;

/// <summary>
/// שירות העלאת תמונות לשרת באמצעות MultipartFormDataContent ו-StreamContent.
/// מדגים שליחת קובץ בינארי (תמונה) יחד עם שדות טקסט (description) בבקשת HTTP POST אחת.
/// </summary>
public class ImageUploadService : IImageUploadService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

    // תמונת PNG תקינה בגודל 4x4 פיקסלים כגיבוי אוניברסלי אם משאב חבילה אינו זמין
    private static readonly byte[] FallbackPngBytes = Convert.FromBase64String(
        "iVBORw0KGgoAAAANSUhEUgAAAAQAAAAECAIAAAAmkwkpAAAADElEQVR4nGP4z8DAwAAFBQECAwMDAwAAAABJRU5ErkJggg==");

    public ImageUploadService()
    {
        _httpClient = new HttpClient();
    }

    public ImageUploadService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ImageSelection?> PickImageFromDeviceAsync()
    {
        List<FileResult> files = await MediaPicker.Default.PickPhotosAsync(new MediaPickerOptions
        {
            Title = "בחרו תמונה לשליחה לשרת",
            SelectionLimit = 1
        });

        FileResult? file = files.FirstOrDefault();
        if (file == null)
        {
            return null;
        }

        await using Stream stream = await file.OpenReadAsync();
        using MemoryStream memoryStream = new MemoryStream();
        await stream.CopyToAsync(memoryStream);

        string contentType = string.IsNullOrWhiteSpace(file.ContentType)
            ? "image/jpeg"
            : file.ContentType;

        return new ImageSelection(file.FileName, contentType, memoryStream.ToArray());
    }

    public async Task<ImageSelection> LoadSampleImageAsync()
    {
        try
        {
            await using Stream assetStream = await FileSystem.OpenAppPackageFileAsync("dotnet_bot.png");
            using MemoryStream ms = new MemoryStream();
            await assetStream.CopyToAsync(ms);
            return new ImageSelection("dotnet_bot.png", "image/png", ms.ToArray());
        }
        catch
        {
            return new ImageSelection("sample-image.png", "image/png", FallbackPngBytes);
        }
    }

    public async Task<ImageUploadResult> UploadImageAsync(ImageSelection image, string description)
    {
        using MultipartFormDataContent form = new MultipartFormDataContent();

        using MemoryStream imageStream = new MemoryStream(image.Bytes);
        using StreamContent fileContent = new StreamContent(imageStream);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(image.ContentType);

        // הוספת קובץ התמונה בשם השדה "file" ושם הקובץ המקורי
        form.Add(fileContent, "file", image.FileName);

        // הוספת שדה טקסט נלווה (תיאור התמונה) באותה בקשה
        using StringContent descriptionContent = new StringContent(description.Trim(), Encoding.UTF8);
        form.Add(descriptionContent, "description");

        HttpResponseMessage response = await _httpClient.PostAsync(APIConfig.ImageUploadUrl, form);
        string rawJson = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            return new ImageUploadResult(
                false,
                (int)response.StatusCode,
                null,
                rawJson,
                $"העלאת התמונה נכשלה (HTTP {(int)response.StatusCode}).");
        }

        ImageUploadResponse? parsed = JsonSerializer.Deserialize<ImageUploadResponse>(rawJson, _jsonOptions);
        return new ImageUploadResult(true, (int)response.StatusCode, parsed, rawJson, string.Empty);
    }
}
