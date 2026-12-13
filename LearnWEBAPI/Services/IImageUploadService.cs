using LearnWebAPI.Models;

namespace LearnWebAPI.Services;

/// <summary>
/// חוזה השירות לבחירת תמונה והעלאתה לשרת באמצעות multipart/form-data.
/// </summary>
public interface IImageUploadService
{
    Task<ImageSelection?> PickImageFromDeviceAsync();
    Task<ImageSelection> LoadSampleImageAsync();
    Task<ImageUploadResult> UploadImageAsync(ImageSelection image, string description);
}
