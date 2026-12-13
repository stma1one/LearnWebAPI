# שלב 6 (ענף `stage-06-auth-login`): התחברות משתמש (`HTTP POST auth/login`), `JWT Token` ותגית `[JsonPropertyName]`

> **תיעוד ה-API של הסדרה:** [תיעוד Auth API ב-JSONMockAPI](https://jsonmockapi.com/docs/)  
> **ענף Git:** `stage-06-auth-login` (מוסיף מסך התחברות מלא `LoginPage`, שירות `AuthApiService`, מודלים עם `[JsonPropertyName]` כולל `snake_case`, וטיפול בקוד `401 Unauthorized`).

---

## המטרה והזרימה

**מה המשתמש מקבל בשלב זה:**  
מסך התחברות מלא (`LoginPage`) הנגיש בלשונית ייעודית ב־`AppShell`, המאפשר להזין אימייל וסיסמה (`user@example.com` / `Password123`), לשלוח בקשת `POST https://fake.jsonmockapi.com/auth/login`, לקבל אסימון **JWT Token**, להציג את פרטי המשתמש ואת תוקף האסימון (`expires_in`), ולראות טיפול מסודר בשגיאת `401 Unauthorized` במקרה של פרטים שגויים.

**זרימת העבודה בשלב 6:**
1. המשתמש מזין `Email` ו־`Password` (או לוחץ על **"מלא דוגמה"**). תנאי `CanExecute` של `LoginCommand` מאפשר שליחה רק כאשר האימייל כולל `@` והסיסמה אינה ריקה.
2. `AuthApiService.LoginAsync` יוצר `LoginRequest`, ממיר אותו ל־JSON (`Serialize`) ושולח `POST auth/login` עם `StringContent` (`UTF-8`, `application/json`).
3. אם השרת מחזיר `401 Unauthorized`, מוחזרת הודעת שגיאה ברורה ללא קריסה ואסימון ה־JWT מנוקה.
4. אם השרת מחזיר `200 OK`, ה־JSON מומר ל־`LoginResponse`: השדה `"expires_in"` (בפורמט `snake_case`) ממופה במפורש למאפיין `ExpiresIn` באמצעות `[JsonPropertyName("expires_in")]`, האסימון נשמר ב־`CurrentToken`, ופרטי המשתמש מוצגים במסך.

**מה נבנה בקוד בשלב 6:**
- מודלים עם תגיות JSON: `Models/LoginRequest.cs`, `Models/LoginResponse.cs`, `Models/AuthUser.cs`.
- שירות הזדהות: `Services/IAuthApiService.cs` ו־`Services/AuthApiService.cs` (נרשם כ־Singleton ב־`MauiProgram.cs`).
- ViewModel ומסך: `ViewModels/LoginViewModel.cs`, `Views/LoginPage.xaml`, `Views/LoginPage.xaml.cs`, וניווט `TabBar` ב־`AppShell.xaml`.
- בדיקות יחידה: `LearnWebAPI.Tests/AuthApiServiceTests.cs` ו־`LoginViewModelTests.cs`.

---

## צילום מסך חי של `LoginPage` (באמצעות MAUI DevFlow)

*(צילום מסך אמיתי מהאפליקציה הפועלת לאחר התחברות חיה מול `https://fake.jsonmockapi.com/auth/login`)*

![צילום מסך חי של מסך ההתחברות LoginPage](../Images/Stage-06-Auth-Login-live.png)

---

## צעד 1: מדוע תגית `[JsonPropertyName]` חיונית במודלים?

**הסבר לפני קוד:**  
ההגדרה `JsonSerializerDefaults.Web` יודעת להתאים אוטומטית בין `PascalCase` ל־`camelCase` (למשל `ProductName` ← `"productName"`), אך היא **אינה** יודעת להתאים שמות בפורמט `snake_case` כמו `"expires_in"`!  
כדי להבטיח מיפוי מדויק ושקוף בין ה־JSON מהשרת למחלקות C#, אנו מוסיפים על **כל** מאפייני המודלים את התגית `[JsonPropertyName("...")]` מתוך `System.Text.Json.Serialization`.

**קובץ:** `LearnWEBAPI/Models/LoginResponse.cs`

```csharp
using System.Text.Json.Serialization;

namespace LearnWebAPI.Models;

public class LoginResponse
{
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("token")]
    public string Token { get; set; } = string.Empty;

    [JsonPropertyName("expires_in")]
    public int ExpiresIn { get; set; }

    [JsonPropertyName("user")]
    public AuthUser? User { get; set; }
}
```

---

## צעד 2: מימוש `AuthApiService.LoginAsync` וטיפול ב-`401 Unauthorized`

**הסבר לפני קוד:**  
בקשת התחברות היא בקשת `HTTP POST` הכוללת גוף JSON (`LoginRequest`). בניגוד לקריאה רגילה שבה מספיק `EnsureSuccessStatusCode()`, במסך Login חשוב להבחין במפורש בקוד `401 Unauthorized` כדי להציג למשתמש הודעה מובנת ("אימייל או סיסמה שגויים") במקום שגיאה טכנית כללית. לאחר הצלחה, ה־`JWT Token` שנשמר ב־`CurrentToken` משמש באפליקציות אמיתיות ככותרת `Authorization: Bearer <token>` בבקשות הבאות.

**קובץ:** `LearnWEBAPI/Services/AuthApiService.cs` (מקטע מרכזי)

```csharp
var payload = new LoginRequest { Email = email.Trim(), Password = password };
string json = JsonSerializer.Serialize(payload, _jsonOptions);
using var content = new StringContent(json, Encoding.UTF8, "application/json");

HttpResponseMessage response = await _httpClient.PostAsync("auth/login", content);
string rawJson = await response.Content.ReadAsStringAsync();

if (response.StatusCode == HttpStatusCode.Unauthorized)
{
    CurrentToken = null;
    return new AuthLoginResult(false, 401, null, rawJson, "שגיאה 401: אימייל או סיסמה שגויים.");
}

LoginResponse? loginResponse = JsonSerializer.Deserialize<LoginResponse>(rawJson, _jsonOptions);
```

---

## אימות ובדיקות לשלב 6

- **בדיקות שירות (`AuthApiServiceTests.cs`):** מאמתות שליחת `POST auth/login`, מיפוי השדה `"expires_in": 3600` למאפיין `ExpiresIn`, שמירת `CurrentToken`, וטיפול בקוד `401 Unauthorized`.
- **בדיקות ViewModel (`LoginViewModelTests.cs`):** מאמתות הצלחה, שגיאת `401`, ו־`CanExecute` עבור אימייל לא תקין.
- **נקודת ביקורת לתלמיד:** מה היה קורה לשדה `ExpiresIn` אילו היינו משמיטים את `[JsonPropertyName("expires_in")]` ומסתמכים רק על `JsonSerializerDefaults.Web`?
