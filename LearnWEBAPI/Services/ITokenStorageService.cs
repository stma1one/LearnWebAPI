namespace LearnWebAPI.Services;

/// <summary>
/// חוזה לשמירה מאובטחת, שליפה ומחיקה של אסימון ה-JWT (Token).
/// ההפרדה לממשק מאפשרת שימוש ב-SecureStorage במכשיר אמיתי ובמימוש מדומה בבדיקות יחידה.
/// </summary>
public interface ITokenStorageService
{
    Task SaveTokenAsync(string token);
    Task<string?> GetTokenAsync();
    void ClearToken();
}
