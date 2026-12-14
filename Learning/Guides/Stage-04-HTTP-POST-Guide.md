# שלב 4 (ענף `stage-04-http-post`): מהאפליקציה לשרת — `POST`, `StringContent`, `ProductResponse` ושגיאות רשת

> **סרטון מלווה (אופציונלי לגיבוי):** [WebAPI - פרק 04: מהאפליקציה לשרת](https://youtu.be/0ilheFP89Ng)  
> **ענף Git:** `stage-04-http-post` — מוסיף שליחת מוצר חדש (`HTTP POST`), מחלקת תגובה `ProductResponse` עם `[JsonPropertyName]`, טיפול מלא בקודי שגיאה (`401`, `404`, `500`), והיכרות עם מתודות העזר `GetFromJsonAsync` ו־`PostAsJsonAsync`.

---

## המטרה והזרימה

- **מה המשתמש מקבל:** טופס יצירת מוצר השולח בקשת `HTTP POST` אמיתית אל `https://fake.jsonmockapi.com/products`, מציג את גוף התשובה הגולמי ב־`ResponseText`, וממיר אותו למחלקת התגובה `ProductResponse`.
- **הזרימה צעד אחר צעד:**
  1. המשתמש מזין שם מוצר, מחיר ומטבע; תנאי `CanExecute` מאפשר שליחה רק כשהקלט תקין.
  2. `ProductApiService.CreateProductAsync` ממיר את `Product` ל־JSON (`Serialize`), עוטף ב־`StringContent` (`UTF-8`, `"application/json"`), ושולח `PostAsync("products", content)`.
  3. לאחר `EnsureSuccessStatusCode()`, התשובה מוצגת ב־`ResponseText` ומתורגמת ל־`ProductResponse` באמצעות `ParseProductResponse`.
  4. בכל כישלון (`401`, `404`, `500`, ניתוק רשת או `JsonException`) מוצגת הודעה ברורה וחיווי `IsLoading` נעצר תמיד ב־`finally`.
- **מה בונים בקוד:** `Models/ProductResponse.cs`, הרחבת `IProductApiService` ו־`ProductApiService`, פקודת `CreateProductCommand` ב־`ProductViewModel`, ובדיקות `POST` ב־`ProductApiServiceTests.cs` ו־`ProductViewModelTests.cs`.

---

## 1. תרשים זרימה וחלוקת אחריות בבקשת POST

```mermaid
sequenceDiagram
    actor User as משתמש
    participant View as ProductPage (View)
    participant VM as ProductViewModel (ViewModel)
    participant Svc as ProductApiService (Service)
    participant API as fake.jsonmockapi.com (WebAPI)

    User->>View: ממלא שם, מחיר ומטבע ולוחץ "שלח (POST)"
    View->>VM: CreateProductCommand (CanExecute מאמת קלט)
    VM->>VM: IsLoading = true, יוצר אובייקט Product
    VM->>Svc: await CreateProductAsync(newProduct)
    Svc->>Svc: JsonSerializer.Serialize() + new StringContent(UTF8, application/json)
    Svc->>API: HTTP POST /products + JSON Body
    API-->>Svc: 201 Created + JSON Response
    Svc->>Svc: EnsureSuccessStatusCode() + ReadAsStringAsync()
    Svc-->>VM: מחזיר Raw JSON (ו-ParseProductResponse -> ProductResponse)
    VM->>VM: מעדכן ResponseText ותצוגה + finally { IsLoading = false }
    VM-->>View: המסך מתעדכן עם התגובה מהשרת
```

---

## 2. צילום מסך חי של שלב 4 (MAUI DevFlow)

![צילום מסך חי של שלב 4 — HTTP POST](../Images/Stage-04-HTTP-POST-live.png)

---

## 3. פירוק פעולות ה-`POST` ב-`ProductApiService`

### מושגים חדשים והסבר לפני הקוד
בבקשת `POST` אנו שולחים נתונים אל השרת, ולכן יש להפוך את האובייקט למחרוזת JSON (`Serialize`) ולארוז אותה ב־`StringContent` עם קידוד `Encoding.UTF8` וסוג תוכן `"application/json"`. שימו לב שאנו מגדירים טיפוס מפורש (`StringContent content = new StringContent(...)`) לקריאות מלאה.

### שדות ופעולות שנוספו ל-`ProductApiService` (שלב 4)

| רכיב (`Member`) | סוג (`Method`) | תפקיד במחלקה |
| :--- | :--- | :--- |
| `CreateProductAsync(Product)` | `Task<string>` | ממיר `Product` ל־JSON, אורז ב־`StringContent` ושולח `POST products` |
| `ParseProductResponse(string)` | `ProductResponse?` | ממיר מחרוזת JSON שהוחזרה מהשרת לאובייקט `ProductResponse` |

### השינוי הקטן בקוד

```csharp
public async Task<string> CreateProductAsync(Product product)
{
    string json = JsonSerializer.Serialize(product, _jsonOptions);
    using StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

    HttpResponseMessage response = await _httpClient.PostAsync("products", content);
    response.EnsureSuccessStatusCode();
    return await response.Content.ReadAsStringAsync();
}
```

---

## 4. פירוק מחלקת התגובה `ProductResponse`

### מושגים חדשים והסבר לפני הקוד
איננו מניחים שהשרת מחזיר תמיד את אותו המבנה בדיוק ששלחנו. לכן מגדירים מחלקת תגובה נפרדת (`ProductResponse`) הבנויה לפי השדות שהשרת מחזיר, עם `[JsonPropertyName]` על כל מאפיין.

### שדות ותכונות ב-`ProductResponse`

| רכיב (`Member`) | סוג (`Property`) | תפקיד במחלקה |
| :--- | :--- | :--- |
| `Id` | `int` | המזהה שהשרת הקצה/החזיר (`[JsonPropertyName("id")]`) |
| `ProductName` | `string` | שם המוצר שחזר בתשובת השרת (`[JsonPropertyName("productName")]`) |
| `Price` | `decimal` | המחיר שחזר בתשובת השרת (`[JsonPropertyName("price")]`) |
| `Currency` | `string` | המטבע שחזר בתשובת השרת (`[JsonPropertyName("currency")]`) |

### השינוי הקטן בקוד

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

> **שגיאות רשת ומתודות קיצור:** `await` אינו מבטיח שהבקשה הצליחה (`401`, `404`, `500`), ולכן תמיד עוטפים ב־`try / catch / finally`. לאחר שמבינים את שלושת השלבים המפורשים, ניתן בקוד מתקדם לקצר באמצעות `GetFromJsonAsync<Product>("products/1")` ו־`PostAsJsonAsync("products", product)`.

---

## אימות ובדיקות לשלב 4

- ב־`ProductApiServiceTests.cs` וב־`ProductViewModelTests.cs` מאומתים: שליחת `POST products`, פענוח `ProductResponse`, שגיאת `500` ואיפוס `IsLoading = false`, ותנאי `CanExecute`.
- **נקודת ביקורת לתלמיד:** יש לנו אובייקט `Product` ורוצים לשלוח אותו ב־`POST` — באיזו פעולה נשתמש (`Serialize` או `Deserialize`), ולמה מעבירים `"application/json"` ל־`StringContent`?
