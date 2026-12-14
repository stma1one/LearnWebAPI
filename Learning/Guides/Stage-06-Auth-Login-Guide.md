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

```mermaid
flowchart TB
    JWT["<b>JWT Token מלא:</b><br/><b>[1]</b> eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9<br/>.<br/><b>[2]</b> eyJzdWIiOiIxIiwibmFtZSI6Ik1vY2sgVXNlciIsImV4cCI6MTc5NzIwMTQwNn0<br/>.<br/><b>[3]</b> N6f3_xO9E5f2II8XL7JkP4iQWqjvb8HtCPzlIZHs-_E"]
    JWT -->|"[1] חלק ראשון"| H["<b>1. Header (כותרת)</b><br/>{ alg: HS256, typ: JWT }<br/>קידוד Base64Url"]
    JWT -->|"[2] חלק שני"| P["<b>2. Payload (מטען נתונים)</b><br/>{ sub: 1, name: Mock User,<br/>email: user@example.com, exp: 1797201406 }<br/>Base64Url בלבד — לא מוצפן!"]
    JWT -->|"[3] חלק שלישי"| S["<b>3. Signature (חתימה דיגיטלית)</b><br/>HMAC-SHA256(Header + Payload, SecretKey)<br/>דוגמה: N6f3_xO9E5f2II8X...<br/>מונע זיוף נתונים"]
    style JWT fill:#f1f5f9,stroke:#475569,color:#0f172a
    style H fill:#dbeafe,stroke:#2563eb,color:#1e3a8a
    style P fill:#fef3c7,stroke:#d97706,color:#78350f
    style S fill:#dcfce7,stroke:#16a34a,color:#14532d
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

## 2. איפה הקוד ששומר ב-`SecureStorage` ואיך שולפים אותו בכל בקשה? (תהליך מלא מקצה לקצה)

כדי שה־JWT Token יישמר בצורה מאובטחת גם לאחר סגירת האפליקציה **ויישלף אוטומטית בכל בקשת רשת** (`GET`, `POST`, `PUT`, `DELETE`), בנינו זרימה מלאה ב־3 תחנות:
1. **שמירה (`SecureTokenStorageService`):** בעת הצלחת `AuthApiService.LoginAsync`, האסימון נשמר מוצפן באמצעות `SecureStorage.Default.SetAsync("auth_jwt_token", token)`.
2. **שליפה וצירוף אוטומטי (`ProductApiService.AttachAuthorizationHeaderAsync`):** לפני כל בקשת מוצרים לשרת, השירות שולף את האסימון מ־`SecureStorage` (`GetTokenAsync()`) ומצרף אותו לכותרת `Authorization: Bearer <token>`.
3. **מחיקה בהתנתקות (`Logout`):** קוראים ל־`SecureStorage.Default.Remove("auth_jwt_token")` ומנקים את `CurrentToken = null`.

| אפשרות אחסון | דוגמת קוד ב-.NET MAUI | רמת אבטחה | מתי להשתמש? |
| :--- | :--- | :--- | :--- |
| **`SecureStorage` (ממומש בפרויקט)** | `await SecureStorage.Default.SetAsync("auth_jwt_token", token);` | **גבוהה** — מוצפן ברמת מערכת ההפעלה (`Keystore` / `Keychain` / `DPAPI`) | ברירת המחדל לשמירת JWT בין הפעלות האפליקציה |
| **זיכרון בלבד (`CurrentToken`)** | `public string? CurrentToken { get; private set; }` | **גבוהה בזמן ריצה** — נמחק בסגירת האפליקציה | לתרגול או לאפליקציות רגישות הדורשות התחברות מחדש בכל פתיחה |
| **`Preferences` / קובץ טקסט** | `Preferences.Set("token", token)` — **אסור!** | **נמוכה (לא מוצפן!)** | **אסור** לשמירת Token או סיסמאות — רק להגדרות תצוגה |

### שלב א': שירות השמירה המאובטחת `SecureTokenStorageService`

**איפה הקוד יושב:** `LearnWEBAPI/Services/ITokenStorageService.cs` ו־`LearnWEBAPI/Services/SecureTokenStorageService.cs` (נרשם כ־Singleton ב־`MauiProgram.cs`). ההפרדה לממשק מאפשרת שימוש ב־`SecureStorage` במכשיר אמיתי וב־`InMemoryTokenStorageService` בבדיקות היחידה.

### שדות, תכונות ופעולות ב-`SecureTokenStorageService`

| רכיב (`Member`) | סוג (`Const / Method`) | תפקיד במחלקה |
| :--- | :--- | :--- |
| `TokenKey` | `private const string` | המפתח הקבוע `"auth_jwt_token"` שבאמצעותו נשמר האסימון |
| `SaveTokenAsync(string token)` | `Task` | שומר את ה־JWT מוצפן ב־`SecureStorage.Default.SetAsync` |
| `GetTokenAsync()` | `Task<string?>` | שולף את ה־JWT מהאחסון המוצפן (`SecureStorage.Default.GetAsync`) |
| `ClearToken()` | `void` | מוחק את ה־JWT מהאחסון בהתנתקות (`SecureStorage.Default.Remove`) |

```csharp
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
```

### שלב ב': איך שולפים את ה-Token ומצרפים אותו בפעולות `GET` / `POST` / `PUT` / `DELETE`?

**איפה הקוד יושב:** `LearnWEBAPI/Services/ProductApiService.cs`. בכל פעולה (`GetProductAsync`, `GetProductsAsync`, `CreateProductAsync`, `UpdateProductAsync`, `DeleteProductAsync`), השירות קורא תחילה לפעולת העזר `AttachAuthorizationHeaderAsync()`, השולפת את ה־Token מ־`ITokenStorageService` ומעדכנת את כותרת `Authorization` של `HttpClient`:

```csharp
private async Task AttachAuthorizationHeaderAsync()
{
    string? token = await _tokenStorage.GetTokenAsync();
    if (!string.IsNullOrWhiteSpace(token))
    {
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }
    else
    {
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }
}

public async Task<Product?> GetProductAsync(int id)
{
    await AttachAuthorizationHeaderAsync();
    HttpResponseMessage response = await _httpClient.GetAsync($"products/{id}");
    response.EnsureSuccessStatusCode();

    string json = await response.Content.ReadAsStringAsync();
    return JsonSerializer.Deserialize<Product>(json, _jsonOptions);
}
```

### תרשים זרימה מלא: שמירה ב-`SecureStorage` ושליפה בבקשת `GET`

```mermaid
sequenceDiagram
    participant Login as LoginPage / AuthApiSvc
    participant Store as SecureTokenStorageSvc
    participant Prod as ProductApiService
    participant API as WebAPI

    Login->>API: POST /auth/login
    API-->>Login: 200 OK (JWT Token)
    Login->>Store: SaveTokenAsync(token)
    Note over Prod,Store: בקריאה הבאה (למשל GET /products/1):
    Prod->>Store: GetTokenAsync()
    Store-->>Prod: מחזיר JWT Token
    Prod->>API: GET /products/1 + Authorization: Bearer token
    API-->>Prod: 200 OK + Product JSON
```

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
    participant User as משתמש
    participant View as View<br/>LoginPage
    participant VM as ViewModel<br/>LoginVM
    participant Svc as Service<br/>AuthApiSvc
    participant API as WebAPI<br/>auth/login

    User->>View: מזין email ו-password ולוחץ התחבר
    View->>VM: LoginCommand (CanExecute)
    VM->>Svc: LoginAsync(email, password)
    Svc->>API: POST /auth/login (JSON)
    alt פרטים נכונים (200 OK)
        API-->>Svc: token, expires_in, user
        Svc->>Svc: Deserialize + שומר CurrentToken
        Svc-->>VM: AuthLoginResult (Success)
        VM-->>View: מציג משתמש + JWT Token
    else פרטים שגויים (401)
        API-->>Svc: 401 Unauthorized
        Svc-->>VM: AuthLoginResult (שגיאת 401)
        VM-->>View: מציג שגיאה ללא קריסה
    end
```

```mermaid
sequenceDiagram
    participant User as משתמש
    participant View as View<br/>RegisterPage
    participant VM as ViewModel<br/>RegisterVM
    participant Svc as Service<br/>AuthApiSvc
    participant API as WebAPI<br/>users

    User->>View: מזין שם, אימייל וסיסמה תואמת
    View->>VM: RegisterCommand (CanExecute)
    VM->>Svc: RegisterAsync(RegisterRequest)
    Svc->>API: POST /users (JSON)
    API-->>Svc: 201 Created (RegisterResponse)
    Svc-->>VM: AuthRegisterResult (Success)
    VM-->>View: מציג נוצר משתמש + ResponseText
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

### א. מימוש `LoginAsync` והסבר מפורט של כל חלק בפעולה

**הסבר מפורט של מה שקורה בקוד:**
1. **בניית אובייקט הבקשה (`LoginRequest`):** אורזים את האימייל (לאחר `Trim()` להסרת רווחים מיותרים) ואת הסיסמה למודל אחד.
2. **סריאליזציה ויצירת `StringContent`:** הופכים את האובייקט לטקסט JSON בעזרת `JsonSerializer.Serialize`, ועוטפים אותו ב־`StringContent` עם `Encoding.UTF8` וכותר `"application/json"`.
3. **שליחת הבקשה וקריאת התשובה:** שולחים `PostAsync("auth/login", content)` וקוראים את הגוף הגולמי (`rawJson`) כדי שנוכל גם להציג אותו ב־`ResponseText` וגם לפענח אותו.
4. **טיפול מפורש ב־`401 Unauthorized`:** בהתחברות לא זורקים חריגה כללית על `401` — מזהים אותו במפורש, מוחקים את `CurrentToken`, ומחזירים הודעה ידידותית למשתמש.
5. **טיפול בשאר שגיאות HTTP:** אם חזר קוד שגיאה אחר (כגון `500`), מוחקים אסימון ומחזירים הודעת שגיאה עם מספר הקוד.
6. **פענוח ואימות JWT:** ממירים את ה־JSON ל־`LoginResponse`, בודקים שהתקבל `Token` לא ריק, ושומרים אותו ב־`CurrentToken`.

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

    // שלב 7: שמירת האסימון בזיכרון וב-SecureStorage והחזרת תוצאת ההצלחה ל-ViewModel
    CurrentToken = loginResponse.Token;
    await _tokenStorage.SaveTokenAsync(loginResponse.Token);
    return new AuthLoginResult(true, (int)response.StatusCode, loginResponse, rawJson, string.Empty);
}
```

### ב. מימוש `SimpleLoginAsync` (התחברות פשוטה ללא JWT) והסבר מפורט

**הסבר לפני קוד ופירוט כל חלק בפעולה:**  
בהתחברות פשוטה אנו מדגימים מצב שבו האפליקציה מאמתת שם משתמש/אימייל וסיסמה מול השרת, אך **אינה מקבלת או שומרת JWT Token**. למה זה חשוב? כדי שתלמידים יבינו את ההבדל המעשי בקוד:
1. **הכנת בקשת האימות ושליחתה:** בדומה ל־`LoginAsync`, ממירים `LoginRequest` ל־JSON ושולחים ל־`auth/login`.
2. **בדיקת הצלחה:** אם הסטטוס אינו תקין (`!response.IsSuccessStatusCode`), מחזירים תוצאת כישלון עם הודעה ברורה.
3. **בניית תשובה ללא אסימון (`Token = string.Empty`):** גם אם השרת החזיר נתונים, אנו יוצרים `LoginResponse` עם `Status = "simple-login-ok"`, `Token = string.Empty`, `ExpiresIn = 0`, ופרטי המשתמש (`AuthUser`) בלבד.
4. **איפוס `CurrentToken = null`:** מבטיחים שאין שום אסימון JWT שמור בזיכרון, כך שהמערכת מתנהגת כהתחברות פשוטה בלבד.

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

### ג. מימוש `RegisterAsync` (יצירת חשבון חדש ב-`POST /users`) והסבר מפורט

**הסבר לפני קוד ופירוט כל חלק בפעולה:**  
פעולת ההרשמה יוצרת משאב משתמש חדש בשרת:
1. **הכנת גוף הבקשה:** ממירים את `RegisterRequest` (`Name`, `Email`, `Password`) למחרוזת JSON ואורזים ב־`StringContent`.
2. **שליחת `POST users`:** פנייה לכתובת המשאב `users` בשיטת `POST` יוצרת משתמש חדש ומחזירה בדרך כלל קוד **`201 Created`**.
3. **בדיקת שגיאות:** אם הבקשה נכשלה, מחזירים `AuthRegisterResult` עם `IsSuccess = false` וקוד השגיאה.
4. **פענוח `RegisterResponse`:** ממירים את ה־JSON שחזר לאובייקט `RegisterResponse` המכיל את ה־`Id` וה־`Username` שהשרת יצר.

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

**הסבר פעולות ה-`LoginViewModel`:**
- **`CanLogin()`:** תנאי `CanExecute` המונע לחיצה על כפתורי ההתחברות בזמן טעינה (`!IsLoading`) או כאשר האימייל אינו מכיל `@` או הסיסמה ריקה.
- **`LoginAsync()`:** מדליק `IsLoading = true`, קורא ל־`_authApiService.LoginAsync(Email, Password)`, מציג את ה־JSON הגולמי ב־`ResponseText`, ואם ההתחברות הצליחה מציג את `UserName`, `JwtToken` ו־`ExpiresInText`. בבלוק `finally` מכבה `IsLoading = false`.
- **`SimpleLoginAsync()`:** קורא ל־`_authApiService.SimpleLoginAsync(Email, Password)`, מציג את פרטי המשתמש ומציין במפורש שהתחברות זו היא ללא JWT Token.
- **`ExecuteLogout()`:** קורא ל־`_authApiService.Logout()`, מאפס את כל מאפייני המשתמש וה־Token במסך ומחזיר `IsLoggedIn = false`.

### שדות, תכונות ופעולות ב-`RegisterViewModel`

| רכיב (`Member`) | סוג (`Property / Command / Method`) | תפקיד במחלקה |
| :--- | :--- | :--- |
| `FullName`, `Email`, `Password`, `ConfirmPassword` | `Property` (`string`) | שדות טופס ההרשמה |
| `CreatedUserSummary` / `HasCreatedUser` | `Property` (`string` / `bool`) | מציג סיכום של החשבון שנוצר (`#id — Name (Email)`) |
| `RegisterCommand` | `ICommand` | מפעיל `RegisterAsync()` רק כש־`CanRegister()` מתקיים |
| `CanRegister()` | `Method` (`bool`) | מוודא שכל השדות מלאים, אורך הסיסמה לפחות 6 תווים, ו־`Password == ConfirmPassword` |

**הסבר פעולות ה-`RegisterViewModel`:**
- **`CanRegister()`:** מונע שליחה לשרת אם אחד השדות ריק, אם האימייל אינו תקין, אם הסיסמה קצרה מ־6 תווים, או אם הסיסמה ואימות הסיסמה אינם זהים.
- **`RegisterAsync()`:** בונה `RegisterRequest`, קורא ל־`_authApiService.RegisterAsync(request)`, מציג את התשובה הגולמית ב־`ResponseText`, ומעדכן את `CreatedUserSummary` עם מזהה המשתמש החדש שחזר מהשרת.

---

## אימות ובדיקות לשלב 6

- ב־`AuthApiServiceTests.cs`, `LoginViewModelTests.cs` ו־`RegisterViewModelTests.cs` מאומתים: `POST /auth/login` (`200 OK` ו־`401`), מיפוי `[JsonPropertyName("expires_in")]`, `SimpleLoginAsync`, `POST /users` (`201 Created`), ואימות סיסמאות תואמות ב־`CanExecute`.
- **נקודות ביקורת לתלמיד:**
  1. האם מותר לשמור סיסמת משתמש בתוך ה־Payload של JWT? מדוע?
  2. מדוע שומרים JWT ב־`SecureStorage` ולא ב־`Preferences`?
  3. מה ההבדל המרכזי במימוש בין `LoginAsync` ל־`SimpleLoginAsync` מבחינת שמירת `CurrentToken`?
