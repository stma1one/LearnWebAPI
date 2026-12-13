# שלב 6 (ענף `stage-06-auth-login`): תהליכי התחברות (`Login`), יצירת חשבון (`Register`), פירוק `JWT` ושמירת `Token`

> **תיעוד ה-API:** [תיעוד Auth API ו-Users API ב-JSONMockAPI](https://jsonmockapi.com/docs/)  
> **ענף Git:** `stage-06-auth-login` — מוסיף מסך התחברות (`LoginPage`: התחברות JWT + התחברות פשוטה), מסך הרשמה (`RegisterPage`: `POST /users`), פירוק מלא של JWT לתלמידי תיכון והנחיות אבטחה לשמירת Token ב־.NET MAUI.

---

## המטרה והזרימה

**מה תלמדו ותבנו בשלב זה:**  
1. כיצד עובד תהליך **יצירת חשבון חדש (Register)** מול `POST /users` (`HTTP 201 Created`).
2. מה ההבדל בין **התחברות פשוטה (שם משתמש וסיסמה בלבד)** לבין **התחברות מבוססת JWT Token** (`POST /auth/login`).
3. **פירוק ברור ומלא של JWT** (3 החלקים: `Header`, `Payload`, `Signature`) בשפה פשוטה לתלמידי תיכון.
4. **היכן מותר והיכן אסור לשמור את ה-Token** באפליקציית .NET MAUI (`SecureStorage` מול זיכרון מול `Preferences`).
5. מדוע תגית **`[JsonPropertyName("expires_in")]`** חיונית במודל `LoginResponse`.

---

## 1. פירוק מלא של JWT לתלמידי תיכון — מה זו המחרוזת הארוכה הזאת?

כאשר ההתחברות מול `POST https://fake.jsonmockapi.com/auth/login` מצליחה (`200 OK`), השרת מחזיר מחרוזת ארוכה שנקראת **JWT (JSON Web Token)** — מעין "צמיד כניסה חתום" שמוכיח לשרת מי המשתמש בלי לשלוח את הסיסמה בכל בקשה מחדש.

אם נסתכל מקרוב, כל JWT מורכב מ־**3 חלקים המופרדים בשתי נקודות (`.`)**:

```text
eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9 . eyJzdWIiOiIxIiwibmFtZSI6Ik1vY2sgVXNlciIsImV4cCI6MTc5NzIwMTQwNn0 . N6f3_xO9E5f2II8XL7JkP4iQWqjvb8HtCPzlIZHs-_E
|___________ חלק 1: Header __________| |___________________ חלק 2: Payload ___________________| |____________ חלק 3: Signature ____________|
```

| חלק ב-JWT | מה יש בתוכו? | דוגמה מפוענחת | חשוב לזכור! |
| :--- | :--- | :--- | :--- |
| **1. Header (כותרת)** | סוג האסימון ואלגוריתם החתימה | `{"alg":"HS256","typ":"JWT"}` | אומר לשרת באיזו שיטה לבדוק את החתימה |
| **2. Payload (מטען / נתונים)** | מידע על המשתמש ותוקף (`sub`, `name`, `email`, `exp`) | `{"name":"Mock User","email":"user@example.com","exp":...}` | **מקודד ב-Base64Url בלבד — לא מוצפן!** כל אחד יכול לקרוא אותו, ולכן **אסור לשים בו סיסמה!** |
| **3. Signature (חתימה דיגיטלית)** | חתימה שהשרת מחשב בעזרת מפתח סודי (`Secret Key`) שנמצא רק אצלו | מחרוזת חתימה קריפטוגרפית | אם מישהו ישנה אפילו אות אחת ב־Payload (למשל ישנה תפקיד ל־`Admin`), החתימה לא תתאים והשרת יחזיר מיד **`401 Unauthorized`**! |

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
| **`Preferences` / קובץ טקסט רגיל** | `Preferences.Set("token", token)` — **לא להשתמש!** | **נמוכה (לא מוצפן!)** | **אסור** לשמירת Token או סיסמאות — שמור רק להגדרות תצוגה לא רגישות (שפה, ערכת נושא) |

> **כלל ברזל בהתנתקות (`Logout`):** תמיד מוחקים את האסימון גם מהזיכרון (`CurrentToken = null`) וגם מ־`SecureStorage.Default.Remove("auth_token")`.

---

## 3. התחברות פשוטה (שם משתמש וסיסמה) לעומת התחברות עם JWT

| קריטריון | התחברות פשוטה (`SimpleLoginAsync`) | התחברות עם JWT (`LoginAsync`) |
| :--- | :--- | :--- |
| **מה נשלח לשרת** | שם משתמש/אימייל וסיסמה | אימייל וסיסמה (`POST /auth/login`) |
| **מה השרת מחזיר** | תשובת אישור / אובייקט משתמש (`AuthUser`) בלבד | אסימון חתום (`token`), תוקף (`expires_in`) ופרטי משתמש |
| **איך ממשיכים בבקשות הבאות** | השרת לא "זוכר" את הלקוח בלי Session או שליחת פרטים שוב | שולחים רק `Authorization: Bearer <token>` בלי לשלוח סיסמה |
| **שימוש מעשי** | תרגילי מבוא פשוטים / הדגמה בסיסית | הסטנדרט המקצועי ב־Web API ובאפליקציות מובייל |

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

## 6. מודלים עם `[JsonPropertyName]` (כולל `expires_in` ב-`snake_case`)

**הסבר לפני קוד:**  
שימו לב שב־JSON שחוזר מ־`auth/login` מופיע השדה `"expires_in"` עם קו תחתון (`snake_case`). ההגדרה `JsonSerializerDefaults.Web` מטפלת רק ב־`camelCase`, ולכן בלי `[JsonPropertyName("expires_in")]` המאפיין `ExpiresIn` היה נשאר `0`!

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

## אימות ובדיקות לשלב 6

- ב־`AuthApiServiceTests.cs`, `LoginViewModelTests.cs` ו־`RegisterViewModelTests.cs` מאומתים: `POST /auth/login` (`200 OK` ו־`401`), מיפוי `[JsonPropertyName("expires_in")]`, `SimpleLoginAsync`, `POST /users` (`201 Created`), ואימות סיסמאות תואמות ב־`CanExecute`.
- **נקודות ביקורת לתלמיד:**
  1. האם מותר לשמור סיסמת משתמש בתוך ה־Payload של JWT? מדוע?
  2. מדוע שומרים JWT ב־`SecureStorage` ולא ב־`Preferences`?
  3. מה יקרה ל־`LoginResponse.ExpiresIn` אם נמחק את `[JsonPropertyName("expires_in")]`?
