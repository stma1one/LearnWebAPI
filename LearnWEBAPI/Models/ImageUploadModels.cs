using System.Text.Json.Serialization;

namespace LearnWebAPI.Models;

/// <summary>
/// מודל התגובה מהשרת לאחר העלאת תמונה באמצעות MultipartFormDataContent.
/// </summary>
public class ImageUploadResponse
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("origin")]
    public string Origin { get; set; } = string.Empty;
}

public record ImageSelection(
    string FileName,
    string ContentType,
    byte[] Bytes);

public record ImageUploadResult(
    bool IsSuccess,
    int StatusCode,
    ImageUploadResponse? Data,
    string RawJson,
    string ErrorMessage);
