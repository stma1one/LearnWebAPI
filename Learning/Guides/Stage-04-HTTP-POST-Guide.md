# שלב 4 (ענף `stage-04-http-post`): מהאפליקציה לשרת — `POST`, `StringContent` ו-`ProductResponse`

> **סרטון מלווה:** [WebAPI - פרק 04: מהאפליקציה לשרת](https://youtu.be/0ilheFP89Ng)  
> **תיעוד ה-API של הסדרה:** [תיעוד JSONMockAPI](https://jsonmockapi.com/docs/)  
> **ענף Git:** `stage-04-http-post` (מוסיף שליחת מוצר חדש עם `HTTP POST`, מחלקת תגובה `ProductResponse`, וטיפול בשגיאות `404` / `401` / `500`).

---

## המטרה והזרימה

**מה המשתמש מקבל בשלב זה:**  
טופס יצירת מוצר השולח בקשת `HTTP POST` אמיתית אל `https://fake.jsonmockapi.com/products`, מציג את גוף התשובה הגולמי ב־`ResponseText` כדי שניתן יהיה לבחון אותו, וממיר אותו למחלקת התגובה `ProductResponse`.

**זרימת העבודה בשלב 4:**
1. המשתמש מזין שם מוצר, מחיר ומטבע; תנאי `CanExecute` של `CreateProductCommand` מאפשר שליחה רק כשהקלט תקין.
2. `ProductApiService.CreateProductAsync` ממיר את `Product` ל־JSON (`Serialize`), עוטף אותו ב־`StringContent(json, Encoding.UTF8, "application/json")`, ושולח `PostAsync("products", content)`.
3. לאחר `EnsureSuccessStatusCode()`, התשובה מוצגת ב־`ResponseText` ומתורגמת לאובייקט `ProductResponse` באמצעות `ParseProductResponse`.
4. בכל כישלון (`404`, `401`, `500`, ניתוק רשת או JSON לא תקין) מוצגת הודעה ברורה וחיווי הטעינה (`IsLoading`) נעצר תמיד בבלוק `finally`.

**מה נבנה בקוד בשלב 4:**
- `Models/ProductResponse.cs`: מחלקת תגובה מותאמת למבנה תשובת השרת.
- `Services/ProductApiService.cs`: מתודות `CreateProductAsync(Product)` ו־`ParseProductResponse(string)`.
- `ViewModels/ProductViewModel.cs`: פקודת `CreateProductCommand` ומיפוי קודי שגיאה (`401`, `404`, `500`).
- בדיקות יחידה חדשות ב־`ProductApiServiceTests.cs` ו־`ProductViewModelTests.cs`.

---

## צילום מסך חי של שלב 4 (באמצעות MAUI DevFlow)

*(צילום מסך אמיתי מהאפליקציה הפועלת לאחר שליחת `POST products` חיה)*

![צילום מסך חי של שלב 4 — HTTP POST](../Images/Stage-04-HTTP-POST-live.png)

---

## צעד 1: הכנת גוף הבקשה (`StringContent`) ושליחת `PostAsync`

**הסבר לפני קוד:**  
בניגוד ל־`GET`, בקשת `POST` נושאת גוף בקשה (Body). אנו מבצעים `Serialize` לאובייקט `Product` למחרוזת JSON, ועוטפים אותו ב־`StringContent` עם קידוד `Encoding.UTF8` וסוג תוכן `"application/json"` כדי שהשרת יידע כיצד לפענח את הנתונים.

**קובץ:** `LearnWEBAPI/Services/ProductApiService.cs`

```csharp
public async Task<string> CreateProductAsync(Product product)
{
    string json = JsonSerializer.Serialize(product, _jsonOptions);
    using var content = new StringContent(json, Encoding.UTF8, "application/json");

    HttpResponseMessage response = await _httpClient.PostAsync("products", content);
    response.EnsureSuccessStatusCode();

    return await response.Content.ReadAsStringAsync();
}
```

---

## צעד 2: מחלקת התגובה `ProductResponse` ומתודות הקיצור

**הסבר לפני קוד:**  
איננו מניחים שהשרת מחזיר תמיד את אותו המבנה ששלחנו. לכן מגדירים מחלקת תגובה ייעודית (`Models/ProductResponse.cs`) בהתאם לשדות שמוחזרים בתשובה, וממירים אליה את ה־JSON עם `Deserialize<ProductResponse>`.

**קובץ:** `LearnWEBAPI/Models/ProductResponse.cs`

```csharp
using System.Text.Json.Serialization;

public class ProductResponse
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("productName")]
    public string ProductName { get; set; } = string.Empty;

    [JsonPropertyName("price")]
    public decimal Price { get; set; }

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;
}
```

> **מתודות עזר לקיצור (System.Net.Http.Json):** לאחר שמבינים את שלושת השלבים המפורשים, ניתן בקוד מתקדם לקצר באמצעות `GetFromJsonAsync<Product>("products/1")` ו־`PostAsJsonAsync("products", product)`. הקוד מתקצר, אך אותם שלבי תקשורת והמרה נשארים בדיוק כפי שלמדנו.

---

## אימות ובדיקות לשלב 4

- **בדיקות שירות (`ProductApiServiceTests.cs`):** מאמתות שליחת `POST products` עם JSON ב־`camelCase`, פענוח `ProductResponse`, וזריקת `HttpRequestException` בקוד `500`.
- **בדיקות ViewModel (`ProductViewModelTests.cs`):** מאמתות עדכון `ResponseText`, טיפול בקוד `500` ואיפוס `IsLoading = false`.
- **נקודת ביקורת לתלמיד:** יש לנו אובייקט `Product` ורוצים לשלוח את הנתונים שלו לשרת — האם נשתמש ב־`Serialize` או ב־`Deserialize`? ומדוע `await` לבדו אינו מבטיח שהבקשה הצליחה?
