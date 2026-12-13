# שלב 6 (ענף `stage-06-auth-login`): תהליכי התחברות (`Login`), יצירת חשבון (`Register`), פירוק `JWT` ושמירת `Token`

> **תיעוד ה-API:** [תיעוד Auth API ו-Users API ב-JSONMockAPI](https://jsonmockapi.com/docs/)  
> **ענף Git:** `stage-06-auth-login` — מוסיף את שירות ההזדהות `AuthApiService`, מסך התחברות (`LoginPage`: התחברות JWT + התחברות פשוטה), מסך הרשמה (`RegisterPage`: `POST /users`), פירוק מלא של JWT לתלמידי תיכון והנחיות אבטחה לשמירת Token ב־.NET MAUI.

---

## המטרה והזרימה

- **מה המשתמש מקבל:** מסך התחברות (`LoginPage`) התומך גם בהתחברות עם **JWT Token** וגם ב**התחברות פשוטה**, ומסך הרשמה (`RegisterPage`) ליצירת חשבון חדש מול `POST /users`.
- **הזרימה צעד אחר צעד:**
  1. בהרשמה (`RegisterPage`): המשתמש ממלא שם, אימייל וסיסמה תואמת ← `RegisterViewModel` קורא ל־`AuthApiService.RegisterAsync` ← `POST /users` מחזיר `201 Created` ופרטי `RegisterResponse`.
  2. בהתחברות (`LoginPage`): המשתמש מזין אימייל וסיסמה (`user@example.com` / `Password123`) ← `LoginViewModel` קורא ל־`AuthApiService.LoginAsync` (עם JWT) או `SimpleLoginAsync` (התחברות פשוטה ללא שמירת אסימון).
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
ההגדרה `JsonSerializerDefaults.Web` מתאימה אוטומטית בין `PascalCase` ל־`camelCase`, אך **אינה** מתאימה שמות ב־`snake_case` כמו `"expires_in"`. לכן `[JsonPropertyName("expires_in")]` הכרחי על `ExpiresIn`.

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

## 7. פירוק מלא של מחלקת השירות `AuthApiService`

### מושגים חדשים והסבר לפני הקוד
מחלקת השירות `AuthApiService` (המממשת את `IAuthApiService`) מרכזת את כל תקשורת ההזדהות וההרשמה מול השרת ב־4 פעולות ברורות:
1. **`LoginAsync`** — התחברות מלאה עם JWT Token.
2. **`SimpleLoginAsync`** — התחברות פשוטה עם שם משתמש וסיסמה בלבד (ללא שמירת Token).
3. **`RegisterAsync`** — יצירת חשבון משתמש חדש (`POST /users`).
4. **`Logout`** — ניקוי האסימון מהזיכרון.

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

### א. מימוש `LoginAsync` והסבר כל חלק בפעולה

```csharp
public async Task<AuthLoginResult> LoginAsync(string email, string password)
{
    // שלב 1: בניית אובייקט הבקשה (LoginRequest) עם אימייל נקי מרווחים וסיסמה
    LoginRequest payload = new LoginRequest
    {
        Email = email.Trim(),
        Password = password
    };

    // שלב 2: המרת האובייקט ל-JSON ואריזתו ב-StringContent עם UTF-8 ו-application/json
    string json = JsonSerializer.Serialize(payload, _jsonOptions);
    using StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

    // שלב 3: שליחת בקשת POST לנתיב auth/login וקריאת גוף התשובה כטקסט
    HttpResponseMessage response = await _httpClient.PostAsync("auth/login", content);
    string rawJson = await response.Content.ReadAsStringAsync();

    // שלב 4: טיפול מפורש בקוד 401 (פרטי התחברות שגויים) — מנקים אסימון ומחזירים הודעה ברורה
    if (response.StatusCode == HttpStatusCode.Unauthorized)
    {
        CurrentToken = null;
        return new AuthLoginResult(false, (int)response.StatusCode, null, rawJson,
            "שגיאה 401: אימייל או סיסמה שגויים (לדוגמה: user@example.com / Password123).");
    }

    // שלב 5: בדיקת כל שגיאת HTTP אחרת (כגון 500)
    if (!response.IsSuccessStatusCode)
    {
        CurrentToken = null;
        return new AuthLoginResult(false, (int)response.StatusCode, null, rawJson,
            $"ההתחברות נכשלה (HTTP {(int)response.StatusCode}).");
    }

    // שלב 6: המרת ה-JSON לאובייקט LoginResponse ואימות שקיבלנו JWT Token תקין
    LoginResponse? loginResponse = JsonSerializer.Deserialize<LoginResponse>(rawJson, _jsonOptions);
    if (loginResponse == null || string.IsNullOrWhiteSpace(loginResponse.Token))
    {
        CurrentToken = null;
        return new AuthLoginResult(false, (int)response.StatusCode, null, rawJson,
            "התקבלה תשובה מהשרת ללא אסימון JWT תקין.");
    }

    // שלב 7: שמירת האסימון בזיכרון והחזרת תוצאת ההצלחה ל-ViewModel
    CurrentToken = loginResponse.Token;
    return new AuthLoginResult(true, (int)response.StatusCode, loginResponse, rawJson, string.Empty);
}
```

### ב. מימוש `SimpleLoginAsync` (התחברות פשוטה ללא JWT) והסבר כל חלק

**הסבר לפני קוד:**  
בהתחברות פשוטה אנו שולחים את שם המשתמש/האימייל והסיסמה לאימות מול השרת, אך **איננו שומרים JWT Token** (`Token = string.Empty`, `ExpiresIn = 0`, `CurrentToken = null`). מטרת הפעולה היא להמחיש לתלמיד את ההבדל בין אימות בסיסי שמחזיר רק פרטי משתמש לבין אימות מבוסס Token.

```csharp
public async Task<AuthLoginResult> SimpleLoginAsync(string usernameOrEmail, string password)
{
    // שלב 1: הכנת בקשת האימות עם שם משתמש/אימייל וסיסמה
    LoginRequest payload = new LoginRequest
    {
        Email = usernameOrEmail.Trim(),
        Password = password
    };

    string json = JsonSerializer.Serialize(payload, _jsonOptions);
    using StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

    // שלב 2: שליחת הבקשה לשרת ובדיקת הצלחה
    HttpResponseMessage response = await _httpClient.PostAsync("auth/login", content);
    string rawJson = await response.Content.ReadAsStringAsync();

    if (!response.IsSuccessStatusCode)
    {
        return new AuthLoginResult(false, (int)response.StatusCode, null, rawJson,
            "התחברות פשוטה נכשלה: שם משתמש או סיסמה שגויים.");
    }

    // שלב 3: חילוץ פרטי המשתמש בלבד — ללא שמירת JWT Token
    LoginResponse? serverData = JsonSerializer.Deserialize<LoginResponse>(rawJson, _jsonOptions);
    LoginResponse simpleData = new LoginResponse
    {
        Status = "simple-login-ok",
        Token = string.Empty,
        ExpiresIn = 0,
        User = serverData?.User ?? new AuthUser
        {
            Id = 1,
            Name = usernameOrEmail.Trim(),
            Email = usernameOrEmail.Trim()
        }
    };

    // שלב 4: בהתחברות פשוטה אין אסימון פעיל בזיכרון
    CurrentToken = null;
    return new AuthLoginResult(true, (int)response.StatusCode, simpleData, rawJson, string.Empty);
}
```

### ג. מימוש `RegisterAsync` (יצירת חשבון חדש ב-`POST /users`) והסבר כל חלק

**הסבר לפני קוד:**  
פעולת ההרשמה שולחת `RegisterRequest` (`Name`, `Email`, `Password`) אל הנתיב `users`. כאשר השרת יוצר משתמש חדש, הוא מחזיר קוד **`201 Created`** וגוף JSON המומר ל־`RegisterResponse` (כולל ה־`Id` שהשרת יצר).

```csharp
public async Task<AuthRegisterResult> RegisterAsync(RegisterRequest request)
{
    // שלב 1: סריאליזציה של RegisterRequest ל-JSON ואריזה ב-StringContent
    string json = JsonSerializer.Serialize(request, _jsonOptions);
    using StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

    // שלב 2: שליחת POST לנתיב users (יצירת משאב חדש)
    HttpResponseMessage response = await _httpClient.PostAsync("users", content);
    string rawJson = await response.Content.ReadAsStringAsync();

    // שלב 3: בדיקה שהשרת החזיר הצלחה (למשל 201 Created)
    if (!response.IsSuccessStatusCode)
    {
        return new AuthRegisterResult(false, (int)response.StatusCode, null, rawJson,
            $"יצירת החשבון נכשלה (HTTP {(int)response.StatusCode}).");
    }

    // שלב 4: המרת ה-JSON ל-RegisterResponse והחזרת התוצאה ל-RegisterViewModel
    RegisterResponse? created = JsonSerializer.Deserialize<RegisterResponse>(rawJson, _jsonOptions);
    return new AuthRegisterResult(true, (int)response.StatusCode, created, rawJson, string.Empty);
}
```

---

## 8. פירוק `LoginViewModel` ו-`RegisterViewModel`

### שדות, תכונות ופעולות ב-`LoginViewModel`

| רכיב (`Member`) | סוג (`Property / Command / Method`) | תפקיד במחלקה |
| :--- | :--- | :--- |
| `Email`, `Password` | `Property` (`string`) | פרטי ההתחברות מהטופס (מפעילים `ChangeCanExecute()`) |
| `IsLoggedIn` | `Property` (`bool`) | שולט בהצגת כרטיס המשתמש המחובר ובזמינות `LogoutCommand` |
| `UserName`, `UserEmail`, `JwtToken`, `ExpiresInText` | `Property` (`string`) | מציגים את פרטי המשתמש, האסימון ותוקפו על המסך |
| `LoginCommand` | `ICommand` | מפעיל `LoginAsync()` (התחברות עם JWT) |
| `SimpleLoginCommand` | `ICommand` | מפעיל `SimpleLoginAsync()` (התחברות פשוטה ללא JWT) |
| `LogoutCommand` | `ICommand` | מוחק את האסימון ב־`AuthApiService` ומנקה את תצוגת המשתמש |
| `CanLogin()` | `Method` (`bool`) | מוודא שהאפליקציה לא בטעינה, האימייל מכיל `@` והסיסמה אינה ריקה |

### שדות, תכונות ופעולות ב-`RegisterViewModel`

| רכיב (`Member`) | סוג (`Property / Command / Method`) | תפקיד במחלקה |
| :--- | :--- | :--- |
| `FullName`, `Email`, `Password`, `ConfirmPassword` | `Property` (`string`) | שדות טופס ההרשמה |
| `CreatedUserSummary` / `HasCreatedUser` | `Property` (`string` / `bool`) | מציג סיכום של החשבון שנוצר (`#id — Name (Email)`) |
| `RegisterCommand` | `ICommand` | מפעיל `RegisterAsync()` רק כש־`CanRegister()` מתקיים |
| `CanRegister()` | `Method` (`bool`) | מוודא שכל השדות מלאים, אורך הסיסמה לפחות 6 תווים, ו־`Password == ConfirmPassword` |

---

## אימות ובדיקות לשלב 6

- ב־`AuthApiServiceTests.cs`, `LoginViewModelTests.cs` ו־`RegisterViewModelTests.cs` מאומתים: `POST /auth/login` (`200 OK` ו־`401`), מיפוי `[JsonPropertyName("expires_in")]`, `SimpleLoginAsync`, `POST /users` (`201 Created`), ואימות סיסמאות תואמות ב־`CanExecute`.
- **נקודות ביקורת לתלמיד:**
  1. האם מותר לשמור סיסמת משתמש בתוך ה־Payload של JWT? מדוע?
  2. מדוע שומרים JWT ב־`SecureStorage` ולא ב־`Preferences`?
  3. מה ההבדל המרכזי במימוש בין `LoginAsync` ל־`SimpleLoginAsync` מבחינת שמירת `CurrentToken`?
