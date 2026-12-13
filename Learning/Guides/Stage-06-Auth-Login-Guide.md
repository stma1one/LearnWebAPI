# שלב 6 (ענף `stage-06-auth-login`): תהליכי התחברות (`Login`), יצירת חשבון (`Register`), פירוק `JWT` ושמירת `Token`

> **תיעוד ה-API:** [תיעוד Auth API ו-Users API ב-JSONMockAPI](https://jsonmockapi.com/docs/)  
> **ענף Git:** `stage-06-auth-login` — מוסיף את שירות ההזדהות `AuthApiService`, מסך התחברות (`LoginPage`: התחברות JWT + התחברות פשוטה), מסך הרשמה (`RegisterPage`: `POST /users`), פירוק מלא של JWT לתלמידי תיכון והנחיות אבטחה לשמירת Token ב־.NET MAUI.

---

## המטרה והזרימה

- **מה המשתמש מקבל:** מסך התחברות (`LoginPage`) התומך גם בהתחברות עם **JWT Token** וגם ב**התחברות פשוטה**, ומסך הרשמה (`RegisterPage`) ליצירת חשבון חדש מול `POST /users`.
- **הזרימה צעד אחר צעד:**
  1. בהרשמה (`RegisterPage`): המשתמש ממלא שם, אימייל וסיסמה תואמת ← `RegisterViewModel` קורא ל־`AuthApiService.RegisterAsync` ← `POST /users` מחזיר `201 Created` ופרטי `RegisterResponse`.
  2. בהתחברות (`LoginPage`): המשתמש מזין אימייל וסיסמה (`user@example.com` / `Password123`) ← `LoginViewModel` קורא ל־`AuthApiService.LoginAsync` (עם JWT) או `SimpleLoginAsync` (פשוט).
  3. בהתחברות JWT: השרת מחזיר `200 OK` עם `token`, `expires_in` (`snake_case` הממופה עם `[JsonPropertyName("expires_in")]`) ופרטי `AuthUser`. ב־`401` מוצגת שגיאה ברורה ללא קריסה.
- **מה בונים בקוד:** מודלים (`LoginRequest`, `LoginResponse`, `AuthUser`, `RegisterRequest`, `RegisterResponse`), שירות (`IAuthApiService`, `AuthApiService`), ViewModels (`LoginViewModel`, `RegisterViewModel`), Views (`LoginPage`, `RegisterPage`) וניווט `TabBar` ב־`AppShell.xaml`.

---

## 1. פירוק מלא של JWT לתלמידי תיכון — מה זו המחרוזת הארוכה הזאת?

כאשר ההתחברות מול `POST https://fake.jsonmockapi.com/auth/login` מצליחה (`200 OK`), השרת מחזיר מחרוזת ארוכה שנקראת **JWT (JSON Web Token)** — "צמיד כניסה חתום" שמוכיח לשרת מי המשתמש בלי לשלוח את הסיסמה בכל בקשה מחדש.

כל JWT מורכב מ־**3 חלקים המופרדים בשתי נקודות (`.`)**:

```text
eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9 . eyJzdWIiOiIxIiwibmFtZSI6Ik1vY2sgVXNlciIsImV4cCI6MTc5NzIwMTQwNn0 . N6f3_xO9E5f2II8XL7JkP4iQWqjvb8HtCPzlIZHs-_E
|___________ חלק 1: Header __________| |___________________ חלק 2: Payload ___________________| |____________ חלק 3: Signature ____________|
```

| חלק ב-JWT | מה יש בתוכו? | דוגמה מפוענחת | חשוב לזכור! |
| :--- | :--- | :--- | :--- |
| **1. Header (כותרת)** | סוג האסימון ואלגוריתם החתימה | `{"alg":"HS256","typ":"JWT"}` | אומר לשרת באיזו שיטה לבדוק את החתימה |
| **2. Payload (מטען / נתונים)** | מידע על המשתמש ותוקף (`sub`, `name`, `email`, `exp`) | `{"name":"Mock User","email":"user@example.com","exp":...}` | **מקודד ב-Base64Url בלבד — לא מוצפן!** כל אחד יכול לקרוא אותו, ולכן **אסור לשים בו סיסמה!** |
| **3. Signature (חתימה דיגיטלית)** | חתימה שהשרת מחשב בעזרת מפתח סודי (`Secret Key`) שנמצא רק אצלו | מחרוזת חתימה קריפטוגרפית | אם מישהו ישנה אפילו אות אחת ב־Payload, החתימה לא תתאים והשרת יחזיר מיד **`401 Unauthorized`**! |

**איך משתמשים ב-JWT בבקשות הבאות?**  
מוסיפים לכל בקשה מוגנת לשרת כותרת HTTP מסוג `Authorization`:
```csharp
_httpClient.DefaultRequestHeaders.Authorization =
    new AuthenticationHeaderValue("Bearer", token);
```

---

## 2. היכן שומרים את ה-Token באפליקציית .NET MAUI?

| אפשרות אחסון | דוגמת קוד ב-.NET MAUI | רמת אבטחה | מתי להשתמש? |
| :--- | :--- | :--- | :--- |
| **`SecureStorage` (מומלץ לייצור)** | `await SecureStorage.Default.SetAsync("auth_token", token);` | **גבוהה** — מוצפן ברמת מערכת ההפעלה (Android Keystore / iOS Keychain / Windows DPAPI) | ברירת המחדל לשמירת JWT כדי שהמשתמש יישאר מחובר גם אחרי סגירת האפליקציה |
| **זיכרון בלבד (`CurrentToken` ב-Singleton)** | `public string? CurrentToken { get; private set; }` | **גבוהה בזמן ריצה** — נמחק אוטומטית בסגירת האפליקציה | מעולה לתרגול לימודי או לאפליקציות רגישות (כמו בנק) שדורשות התחברות מחדש בכל פתיחה |
| **`Preferences` / קובץ טקסט רגיל** | `Preferences.Set("token", token)` — **לא להשתמש!** | **נמוכה (לא מוצפן!)** | **אסור** לשמירת Token או סיסמאות — שמור רק להגדרות תצוגה לא רגישות |

> **כלל ברזל בהתנתקות (`Logout`):** מוחקים את האסימון גם מהזיכרון (`CurrentToken = null`) וגם מ־`SecureStorage.Default.Remove("auth_token")`.

---

## 3. התחברות פשוטה (שם משתמש וסיסמה) לעומת התחברות עם JWT

| קריטריון | התחברות פשוטה (`SimpleLoginAsync`) | התחברות עם JWT (`LoginAsync`) |
| :--- | :--- | :--- |
| **מה נשלח לשרת** | שם משתמש/אימייל וסיסמה | אימייל וסיסמה (`POST /auth/login`) |
| **מה השרת מחזיר** | תשובת אישור / אובייקט משתמש (`AuthUser`) בלבד | אסימון חתום (`token`), תוקף (`expires_in`) ופרטי משתמש |
| **איך ממשיכים בבקשות הבאות** | השרת לא "זוכר" את הלקוח בלי Session או שליחת פרטים שוב | שולחים רק `Authorization: Bearer <token>` בלי לשלוח סיסמה |

---

## 4. תרשימי זרימה: התחברות (`Login`) ויצירת חשבון (`Register`)

```mermaid
sequenceDiagram
    actor User as משתמש
    participant View as LoginPage (View)
    participant VM as LoginViewModel (ViewModel)
    participant Svc as AuthApiService (Service)
    participant API as fake.jsonmockapi.com (WebAPI)

    User->>View: מזין email + password ולוחץ "התחבר עם JWT"
    View->>VM: LoginCommand (CanExecute בודק @ וסיסמה)
    VM->>Svc: await LoginAsync(email, password)
    Svc->>API: HTTP POST /auth/login (LoginRequest JSON)
    alt פרטים נכונים
        API-->>Svc: 200 OK (status, token, expires_in, user)
        Svc->>Svc: Deserialize<LoginResponse> ([JsonPropertyName("expires_in")]) + שומר CurrentToken
        Svc-->>VM: AuthLoginResult (IsSuccess=true, Data)
        VM-->>View: מציג Mock User, expires_in ו-JWT Token
    else פרטים שגויים
        API-->>Svc: 401 Unauthorized
        Svc-->>VM: AuthLoginResult (IsSuccess=false, הודעת 401)
        VM-->>View: מציג שגיאה ברורה ללא קריסה
    end
```

```mermaid
sequenceDiagram
    actor User as משתמש
    participant View as RegisterPage (View)
    participant VM as RegisterViewModel (ViewModel)
    participant Svc as AuthApiService (Service)
    participant API as fake.jsonmockapi.com (WebAPI)

    User->>View: מזין שם, אימייל, סיסמה ואימות סיסמה ולוחץ "צור חשבון"
    View->>VM: RegisterCommand (CanExecute בודק Password == ConfirmPassword)
    VM->>Svc: await RegisterAsync(RegisterRequest)
    Svc->>API: HTTP POST /users (RegisterRequest JSON)
    API-->>Svc: 201 Created (RegisterResponse: id, name, email, username)
    Svc-->>VM: AuthRegisterResult (IsSuccess=true, Data)
    VM-->>View: מציג "נוצר משתמש #id" + ResponseText
```

---

## 5. צילומי מסך חיים (MAUI DevFlow) — `LoginPage` ו-`RegisterPage`

![צילום מסך חי של מסך ההתחברות LoginPage](../Images/Stage-06-Auth-Login-live.png)

![צילום מסך חי של מסך יצירת החשבון RegisterPage](../Images/RegisterPage-live.png)

---

## 6. פירוק מודל התגובה `LoginResponse` ותגית `[JsonPropertyName("expires_in")]`

### מושגים חדשים והסבר לפני הקוד
הגדרה `JsonSerializerDefaults.Web` מתאימה אוטומטית בין `PascalCase` ל־`camelCase`, אך **אינה** מתאימה שמות ב־`snake_case` כמו `"expires_in"`. לכן `[JsonPropertyName("expires_in")]` הכרחי על `ExpiresIn`.

### שדות ותכונות ב-`LoginResponse`

| רכיב (`Member`) | סוג (`Property`) | תפקיד במחלקה |
| :--- | :--- | :--- |
| `Status` | `string` | סטטוס התשובה מהשרת (`[JsonPropertyName("status")]`) |
| `Token` | `string` | אסימון ה־JWT (`[JsonPropertyName("token")]`) |
| `ExpiresIn` | `int` | תוקף האסימון בשניות (`[JsonPropertyName("expires_in")]`) |
| `User` | `AuthUser?` | אובייקט מקונן של פרטי המשתמש (`[JsonPropertyName("user")]`) |

### השינוי הקטן בקוד

```csharp
using System.Text.Json.Serialization;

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

## 7. פירוק מחלקת השירות `AuthApiService`

### מושגים חדשים והסבר לפני הקוד
מחלקת השירות `AuthApiService` (המממשת את `IAuthApiService`) מרכזת את כל תקשורת ההזדהות וההרשמה מול השרת: התחברות עם JWT, התחברות פשוטה, יצירת משתמש חדש (`POST /users`) והתנתקות, תוך שימוש בטיפוסים מפורשים (`StringContent content = ...`).

### שדות, תכונות ופעולות ב-`AuthApiService`

| רכיב (`Member`) | סוג (`Field / Property / Method`) | תפקיד במחלקה |
| :--- | :--- | :--- |
| `_httpClient` | `Field` (`HttpClient`) | לקוח ה־HTTP המוגדר לכתובת `APIConfig.BaseUrl` |
| `_jsonOptions` | `Field` (`JsonSerializerOptions`) | הגדרות `JsonSerializerDefaults.Web` לסריאליזציה ודה־סריאליזציה |
| `CurrentToken` | `Property` (`string?`) | מחזיק בזיכרון את ה־JWT Token הפעיל לאחר התחברות מוצלחת |
| `LoginAsync(email, password)` | `Method` (`Task<AuthLoginResult>`) | שולח `POST auth/login`, ממפה `LoginResponse`, שומר `CurrentToken` ומטפל ב־`401` |
| `SimpleLoginAsync(usernameOrEmail, password)` | `Method` (`Task<AuthLoginResult>`) | מדגים התחברות פשוטה עם שם משתמש וסיסמה בלבד (ללא שמירת JWT) |
| `RegisterAsync(RegisterRequest)` | `Method` (`Task<AuthRegisterResult>`) | שולח `POST users` וממפה את תשובת `201 Created` ל־`RegisterResponse` |
| `Logout()` | `Method` (`void`) | מאפס את `CurrentToken` ל־`null` בעת התנתקות |

### השינוי הקטן בקוד

```csharp
public async Task<AuthLoginResult> LoginAsync(string email, string password)
{
    LoginRequest payload = new LoginRequest
    {
        Email = email.Trim(),
        Password = password
    };

    string json = JsonSerializer.Serialize(payload, _jsonOptions);
    using StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

    HttpResponseMessage response = await _httpClient.PostAsync("auth/login", content);
    string rawJson = await response.Content.ReadAsStringAsync();

    if (response.StatusCode == HttpStatusCode.Unauthorized)
    {
        CurrentToken = null;
        return new AuthLoginResult(false, 401, null, rawJson, "שגיאה 401: אימייל או סיסמה שגויים.");
    }

    LoginResponse? loginResponse = JsonSerializer.Deserialize<LoginResponse>(rawJson, _jsonOptions);
    CurrentToken = loginResponse?.Token;
    return new AuthLoginResult(true, (int)response.StatusCode, loginResponse, rawJson, string.Empty);
}
```

---

## אימות ובדיקות לשלב 6

- ב־`AuthApiServiceTests.cs`, `LoginViewModelTests.cs` ו־`RegisterViewModelTests.cs` מאומתים: `POST /auth/login` (`200 OK` ו־`401`), מיפוי `[JsonPropertyName("expires_in")]`, `SimpleLoginAsync`, `POST /users` (`201 Created`), ואימות סיסמאות תואמות ב־`CanExecute`.
- **נקודות ביקורת לתלמיד:**
  1. האם מותר לשמור סיסמת משתמש בתוך ה־Payload של JWT? מדוע?
  2. מדוע שומרים JWT ב־`SecureStorage` ולא ב־`Preferences`?
  3. מה יקרה ל־`LoginResponse.ExpiresIn` אם נמחק את `[JsonPropertyName("expires_in")]`?
