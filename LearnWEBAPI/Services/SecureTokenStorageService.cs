namespace LearnWebAPI.Services;

/// <summary>
/// מממש שמירה מוצפנת של ה-JWT Token באמצעות SecureStorage של .NET MAUI
/// (Android Keystore / iOS Keychain / Windows DPAPI).
/// </summary>
public class SecureTokenStorageService : ITokenStorageService
{
    private const string TokenKey = "auth_jwt_token";

    public async Task SaveTokenAsync(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            ClearToken();
            return;
        }

        await SecureStorage.Default.SetAsync(TokenKey, token);
    }

    public async Task<string?> GetTokenAsync()
    {
        return await SecureStorage.Default.GetAsync(TokenKey);
    }

    public void ClearToken()
    {
        SecureStorage.Default.Remove(TokenKey);
    }
}
