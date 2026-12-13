# שלב 3 (ענף `stage-03-http-get`): מהשרת למסך — `HttpClient`, `ProductApiService` ו-Singleton DI

> **סרטון מלווה (אופציונלי לגיבוי):** [WebAPI - פרק 03: מהשרת למסך](https://youtu.be/qiL5FlEBMN8)  
> **תיעוד השירות:** [תיעוד JSONMockAPI](https://jsonmockapi.com/docs/)  
> **ענף Git:** `stage-03-http-get` — מחליף את השירות המדומה בשירות רשת אמיתי (`ProductApiService` עם `HttpClient` ו־`APIConfig`) המבצע בקשות `HTTP GET` אמיתיות.

---

## המטרה והזרימה

**מה תלמדו ותבנו בשלב זה:**  
כיצד בקשת `HTTP GET` בנויה בפועל (שיטה, כתובת, כותרות כמו `Accept: application/json`, קוד מצב `200 OK`, כותרת `Content-Type` וגוף תשובה), כיצד עובד `HttpClient` ב־.NET MAUI, מדוע רושמים את `ProductApiService` כ־**Singleton** ב־Dependency Injection, וכיצד שומרים על ממשק משתמש זורם באמצעות `async / await` ו־`IsLoading`.

---

## 1. אנטומיה של בקשת HTTP GET ותשובת השרת

כאשר האפליקציה מבקשת את המוצר הראשון (`GET products/1`):
- **הבקשה (Request):** כוללת שיטה (`GET`), כתובת (`https://fake.jsonmockapi.com/products/1`), וכותרות (`Accept: application/json` המציינת שאנו מצפים ל־JSON). בבקשת `GET` **אין גוף בקשה**.
- **התשובה (Response):** חוזרת בתוך אובייקט `HttpResponseMessage` הכולל:
  1. **קוד מצב (Status Code):** למשל `200 OK` להצלחה, `404 Not Found` כשהמוצר לא נמצא.
  2. **כותרות (Headers):** למשל `Content-Type: application/json`.
  3. **גוף התשובה (Body):** מחרוזת טקסט JSON — היא **עדיין לא** אובייקט `Product` עד שמבצעים `Deserialize`.

---

## 2. תרשים זרימה וחלוקת אחריות בבקשת GET

| שכבה | אחריות מדויקת בבקשת GET | מה אסור לשכבה זו לעשות |
| :--- | :--- | :--- |
| **`View` (`ProductPage`)** | מציג `ProductName`, `PriceText`, `ActivityIndicator` ומפעיל `Command` | אסור לשלוח בקשות רשת או לפרש JSON בקובץ העמוד |
| **`ViewModel` (`ProductViewModel`)** | מדליק/מכבה `IsLoading`, קורא ל־`IProductApiService`, מעדכן מאפיינים ומציג שגיאות | אסור ליצור `new HttpClient()` או `new ProductApiService()` |
| **`Service` (`ProductApiService`)** | שולח `GetAsync`, בודק `EnsureSuccessStatusCode()`, קורא טקסט ומבצע `Deserialize` | אסור לגעת בפקדי UI או ב־`DisplayAlertAsync` |

```mermaid
sequenceDiagram
    actor User as משתמש
    participant View as ProductPage (View)
    participant VM as ProductViewModel (ViewModel)
    participant Svc as ProductApiService (Service)
    participant API as fake.jsonmockapi.com (WebAPI)

    User->>View: מזין Id=1 ולוחץ "טען (GET)"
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

## 3. צילום מסך חי של שלב 3 (MAUI DevFlow)

![צילום מסך חי של שלב 3 — HTTP GET](../Images/Stage-03-HTTP-GET-live.png)

---

## 4. `APIConfig`, `ProductApiService` ורישום Singleton ב-DI

**הסבר לפני קוד:**  
- **`APIConfig.BaseUrl`** מרכז את כתובת השרת במקום אחד (`https://fake.jsonmockapi.com/`).
- **`HttpClient`** נוצר **פעם אחת בלבד בבנאי** של `ProductApiService` (ולא מחדש בכל בקשה כדי למנוע בזבוז חיבורי רשת).
- רישום **`AddSingleton<IProductApiService, ProductApiService>()`** ב־`MauiProgram.cs` מבטיח שנוצר מופע אחד בלבד של השירות לכל האפליקציה, וה־DI מזריק אותו אוטומטית לבנאי של `ProductViewModel`.

**קובץ:** `LearnWEBAPI/Services/ProductApiService.cs`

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
- **נקודת ביקורת לתלמיד:** באיזו שורה הטקסט מהשרת הופך לאובייקט C#, ומדוע חובה לכבות `IsLoading = false` בתוך בלוק `finally`?
