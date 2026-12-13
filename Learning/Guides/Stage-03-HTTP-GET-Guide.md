# שלב 3 (ענף `stage-03-http-get`): מהשרת למסך — `HttpClient`, `ProductApiService` ו-DI

> **סרטון מלווה:** [WebAPI - פרק 03: מהשרת למסך](https://youtu.be/qiL5FlEBMN8)  
> **תיעוד ה-API של הסדרה:** [תיעוד JSONMockAPI](https://jsonmockapi.com/docs/)  
> **ענף Git:** `stage-03-http-get` (מוסיף לראשונה את תיקיית `Services/` עם `APIConfig`, `IProductApiService`, `ProductApiService` ורישום DI ב־`MauiProgram.cs`).

---

## המטרה והזרימה

**מה המשתמש מקבל בשלב זה:**  
לראשונה האפליקציה פונה בפועל לשרת `https://fake.jsonmockapi.com` באמצעות בקשת `HTTP GET`, מקבלת תשובת JSON אמיתית, ממירה אותה לאובייקט `Product` ומציגה את `ProductName` ו־`PriceText` על המסך — תוך הפרדה נקייה בין שכבת השירות לבין ה־ViewModel.

**זרימת העבודה בשלב 3:**
1. המשתמש מזין מזהה (`ProductId = 1`) ולוחץ על **"טען מהשרת (GET)"** (או על **"טען 10 מוצרים"** עבור `products?length=10`).
2. `ProductViewModel` מפעיל `IsLoading = true` וקורא ל־`_productApiService.GetProductAsync(ProductId)`.
3. `ProductApiService` מבצע 3 שלבים מפורשים: (א) שולח `GetAsync($"products/{id}")`, (ב) בודק הצלחה עם `EnsureSuccessStatusCode()`, (ג) קורא את הטקסט עם `ReadAsStringAsync()` ומבצע `JsonSerializer.Deserialize<Product>` עם `JsonSerializerDefaults.Web`.
4. ה־ViewModel מעדכן את `ProductName` ו־`PriceText` (תוך שימוש ב־`Currency` מהנתונים) ומכבה `IsLoading = false` ב־`finally`.

**מה נבנה בקוד בשלב 3:**
- `Services/APIConfig.cs`: כתובת הבסיס המרכזית `https://fake.jsonmockapi.com/`.
- `Services/IProductApiService.cs` ו־`Services/ProductApiService.cs`: לקוח `HttpClient` יחיד בבנאי + `GetProductAsync` ו־`GetProductsAsync`.
- `MauiProgram.cs`: הוספת `RegisterServices()` ורישום `ProductApiService` כ־**Singleton**.
- `ViewModels/ProductViewModel.cs`: הזרקת `IProductApiService` בבנאי ופקודות `GET` אסינכרוניות.
- `LearnWebAPI.Tests/ProductApiServiceTests.cs` ו־`FakeProductApiService.cs`.

---

## הדמיה ויזואלית של מסך שלב 3

*(מודל HTML ויזואלי להמחשת מסך בקשת ה-GET בשלב 3)*

![סקירת מסך שלב 3 — HTTP GET](../Images/Stage-03-HTTP-GET-overview.png)

---

## צעד 1: מחלקת התצורה `APIConfig`

**הסבר לפני קוד:**  
כדי שלא נפזר כתובות URL קשיחות במחלקות שונות, נרכז את כתובת הבסיס במחלקה סטטית אחת (`Services/APIConfig.cs`). שימו לב שזו כתובת השירות עצמו (`fake.jsonmockapi.com`) ולא כתובת עמוד התיעוד (`jsonmockapi.com/docs`).

**קובץ:** `LearnWEBAPI/Services/APIConfig.cs`

```csharp
namespace LearnWebAPI.Services;

public static class APIConfig
{
    public const string BaseUrl = "https://fake.jsonmockapi.com/";
}
```

---

## צעד 2: בניית `ProductApiService` ו־3 השלבים של `GetProductAsync`

**הסבר לפני קוד:**  
`HttpClient` מיועד לשימוש חוזר — לכן יוצרים אותו **פעם אחת בבנאי** של `ProductApiService`, מגדירים לו את `BaseAddress` מתוך `APIConfig` ואת כותרת `Accept: application/json`, ורושמים את השירות כ־**Singleton** ב־DI.  
ב־`GetProductAsync(int id)` רואים בבירור את שלושת השלבים מהסרטון: בקשת רשת (`GetAsync`), בדיקת סטטוס (`EnsureSuccessStatusCode`), וקריאת הטקסט + `Deserialize` (השורה שבה הטקסט הופך לאובייקט C#!).

![בלוק כרטיס HTTP GET](../Images/Stage-03-HTTP-GET-block2-get-card.png)

**קובץ:** `LearnWEBAPI/Services/ProductApiService.cs`

```csharp
public async Task<Product?> GetProductAsync(int id)
{
    HttpResponseMessage response = await _httpClient.GetAsync($"products/{id}");
    response.EnsureSuccessStatusCode();

    string json = await response.Content.ReadAsStringAsync();
    return JsonSerializer.Deserialize<Product>(json, _jsonOptions);
}
```

---

## צעד 3: רישום Singleton ב-DI (`MauiProgram.cs`) והזרקה ל-ViewModel

**הסבר לפני קוד:**  
`Dependency Injection` (DI) הוא מנגנון של .NET MAUI היוצר את האובייקטים ומספק אותם אוטומטית לבנאי של המחלקות שזקוקות להם. רישום `ProductApiService` כ־`Singleton` מבטיח מופע אחד בלבד של השירות ושל ה־`HttpClient` לכל חיי האפליקציה.

**קובץ:** `LearnWEBAPI/MauiProgram.cs`

```csharp
private static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
{
    builder.Services.AddSingleton<IProductApiService, ProductApiService>();
    return builder;
}
```

---

## אימות ובדיקות לשלב 3

- **בדיקות שירות (`ProductApiServiceTests.cs`):** בודקות באמצעות `MockHttpMessageHandler` את הנתיבים `products/1` ו־`products?length=10`, פענוח JSON, וזריקת `HttpRequestException` בקוד `404`.
- **בדיקות ViewModel (`ProductViewModelTests.cs`):** מאמתות הצלחה ושגיאת HTTP, כולל הבטחת איפוס `IsLoading = false`.
- **נקודת ביקורת לתלמיד:** באיזו שורה בדיוק בתוך `GetProductAsync` הטקסט שהגיע מהשרת הופך לאובייקט `Product`? ולמה רשמנו את `ProductApiService` כ־`Singleton` ולא יצרנו `new HttpClient()` בכל לחיצה?
