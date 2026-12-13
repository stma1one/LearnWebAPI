namespace LearnWebAPI.Services;

/// <summary>
/// שירות להצגת חלונות אישור למשתמש (משתמש ב-DisplayAlertAsync של .NET 10 MAUI).
/// </summary>
public interface IDialogService
{
    Task<bool> ConfirmAsync(string title, string message, string accept, string cancel);
}
