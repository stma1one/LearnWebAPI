# שלב 3 (ענף `stage-03-http-get`): מהשרת למסך — מחלקת `ProductApiService`, `HttpClient` ו-Singleton DI

> **סרטון מלווה (אופציונלי לגיבוי):** [WebAPI - פרק 03: מהשרת למסך](https://youtu.be/qiL5FlEBMN8)  
> **תיעוד השירות:** [תיעוד JSONMockAPI](https://jsonmockapi.com/docs/)  
> **ענף Git:** `stage-03-http-get` — מחליף את השירות המדומה בשירות רשת אמיתי (`ProductApiService` עם `HttpClient` ו־`APIConfig`) המבצע בקשות `HTTP GET` אמיתיות.

---

## המטרה והזרימה

- **מה המשתמש מקבל:** טעינת מוצר בודד (`GET products/{id}`) או רשימת 10 מוצרים (`GET products?length=10`) בזמן אמת מהשרת `https://fake.jsonmockapi.com`, עם חיווי טעינה (`IsLoading`) והצגת שגיאות תקשורת.
- **הזרימה צעד אחר צעד:**
  1. המשתמש מזין `ProductId` ולוחץ על **"טען מהשרת (GET)"**.
  2. `ProductViewModel` מדליק `IsLoading = true` וקורא ל־`_productApiService.GetProductAsync(ProductId)`.
  3. `ProductApiService` שולח `HttpClient.GetAsync($"products/{id}")`, מוודא הצלחה עם `EnsureSuccessStatusCode()`, קורא את גוף התשובה כמחרוזת וממיר ל־`Product` עם `JsonSerializer.Deserialize`.
  4. ה־ViewModel מעדכן את `ProductName` ו־`PriceText` ומכבה `IsLoading = false` ב־`finally`.
- **מה בונים בקוד:** `Services/APIConfig.cs`, `Services/IProductApiService.cs`, `Services/ProductApiService.cs`, רישום `AddSingleton<IProductApiService, ProductApiService>()` ב־`MauiProgram.cs`, ובדיקות `ProductApiServiceTests.cs`.

---

## 1. אנטומיה של בקשת HTTP GET וחלוקת אחריות

| שכבה | אחריות מדויקת בבקשת GET | מה אסור לשכבה זו לעשות |
| :--- | :--- | :--- |
| **`View` (`ProductPage`)** | מציג `ProductName`, `PriceText`, `ActivityIndicator` ומפעיל `Command` | אסור לשלוח בקשות רשת או לפרש JSON בקובץ העמוד |
| **`ViewModel` (`ProductViewModel`)** | מדליק/מכבה `IsLoading`, קורא ל־`IProductApiService`, מעדכן מאפיינים ומציג שגיאות | אסור ליצור `new HttpClient()` או `new ProductApiService()` |
| **`Service` (`ProductApiService`)** | שולח `GetAsync`, בודק `EnsureSuccessStatusCode()`, קורא טקסט ומבצע `Deserialize` | אסור לגעת בפקדי UI או בחלונות התראה |

```mermaid
sequenceDiagram
    actor User as משתמש
    participant View as ProductPage (View)
    participant VM as ProductViewModel (ViewModel)
    participant Svc as ProductApiService (Service)
    participant API as fake.jsonmockapi.com (WebAPI)

    User->>View: מזין Id=1 ולוחץ "טען מהשרת (GET)"
    View->>VM: LoadProductFromApiCommand
    VM->>VM: IsLoading = true, ErrorMessage = ""
    VM->>Svc: await GetProductAsync(1)
    Svc->>API: HTTP GET /products/1 (Accept: application/json)
    API-->>Svc: 200 OK + JSON String
    Svc->>Svc: EnsureSuccessStatusCode() + ReadAsStringAsync() + Deserialize<Product>()
    Svc-->>VM: מחזיר Product (Id=1, ProductName, Price, Currency)
    VM->>VM: מעדכן ProductName, PriceText + finally { IsLoading = false }
    VM-->>View: PropertyChanged מרענן את המסך
```

---

## 2. צילום מסך חי של שלב 3 (MAUI DevFlow)

![צילום מסך חי של שלב 3 — HTTP GET](../Images/Stage-03-HTTP-GET-live.png)

---

## 3. פירוק מחלקת התצורה `APIConfig`

### מושגים חדשים והסבר לפני הקוד
כדי שכתובת השרת לא תהיה מפוזרת בקוד, מרכזים אותה במחלקה סטטית אחת. כתובת השירות היא `https://fake.jsonmockapi.com/` (ולא כתובת עמוד התיעוד `jsonmockapi.com/docs`).

### שדות ותכונות ב-`APIConfig`

| רכיב (`Member`) | סוג (`Const Field`) | תפקיד במחלקה |
| :--- | :--- | :--- |
| `BaseUrl` | `public const string` | כתובת הבסיס המרכזית של ה־Web API (`https://fake.jsonmockapi.com/`) |

```csharp
namespace LearnWebAPI.Services;

public static class APIConfig
{
    public const string BaseUrl = "https://fake.jsonmockapi.com/";
}
```

---

## 4. פירוק מחלקת השירות `ProductApiService`

### מושגים חדשים והסבר לפני הקוד
`HttpClient` היא המחלקה המובנית של .NET לשליחת בקשות HTTP וקבלת `HttpResponseMessage`. את ה־`HttpClient` יוצרים **פעם אחת בלבד בבנאי** של `ProductApiService` ורושמים את השירות כ־**Singleton** ב־`MauiProgram.cs`, כך שכל האפליקציה חולקת את אותו מופע ואותם חיבורי רשת.

### איפה הקוד שייך ולמה
`LearnWEBAPI/Services/ProductApiService.cs` — שכבת ה־`Service` אחראית באופן בלעדי על תקשורת HTTP והמרת ה־JSON מהשרת.

### שדות, תכונות ופעולות ב-`ProductApiService`

| רכיב (`Member`) | סוג (`Field / Constructor / Method`) | תפקיד במחלקה |
| :--- | :--- | :--- |
| `_httpClient` | `Field` (`HttpClient`) | לקוח ה־HTTP היחיד של השירות, מוגדר עם `BaseAddress` וכותרת `Accept: application/json` |
| `_jsonOptions` | `Field` (`JsonSerializerOptions`) | הגדרות `JsonSerializerDefaults.Web` לפענוח JSON |
| `ProductApiService()` | `Constructor` | יוצר `HttpClient` פעם אחת עם `APIConfig.BaseUrl` |
| `ProductApiService(HttpClient)` | `Constructor` | בנאי עזר להזרקת `HttpClient` מדומה בבדיקות יחידה |
| `GetProductAsync(int id)` | `Method` (`Task<Product?>`) | שולח `GET products/{id}`, מאמת הצלחה וממיר ל־`Product` |
| `GetProductsAsync(int length)` | `Method` (`Task<List<Product>>`) | שולח `GET products?length={length}` ומחזיר רשימת מוצרים |

### השינוי הקטן בקוד

```csharp
public async Task<Product?> GetProductAsync(int id)
{
    // שלב 1: בקשת רשת אסינכרונית (לא חוסמת את ממשק המשתמש)
    HttpResponseMessage response = await _httpClient.GetAsync($"products/{id}");

    // שלב 2: אימות הצלחה (זורק HttpRequestException אם קוד המצב אינו 2xx)
    response.EnsureSuccessStatusCode();

    // שלב 3: קריאת מחרוזת ה-JSON והמרתה לאובייקט Product
    string json = await response.Content.ReadAsStringAsync();
    return JsonSerializer.Deserialize<Product>(json, _jsonOptions);
}
```

---

## אימות ובדיקות לשלב 3

- ב־`ProductApiServiceTests.cs` נבדקים `GetProductAsync(1)`, `GetProductsAsync(10)` וזריקת `HttpRequestException` בקוד `404` באמצעות `MockHttpMessageHandler`.
- **נקודת ביקורת לתלמיד:** באיזו שורה הטקסט מהשרת הופך לאובייקט `Product`, ומדוע רושמים את `ProductApiService` כ־`Singleton` ולא יוצרים `new HttpClient()` בכל לחיצה?
