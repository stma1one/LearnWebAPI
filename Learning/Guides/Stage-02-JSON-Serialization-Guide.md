# שלב 2 (ענף `stage-02-json-serialization`): מהו JSON? — הגדרת מחלקת `Service` (`MockProductApiService`) ו-Separation of Concerns

> **סרטון מלווה (אופציונלי לגיבוי):** [WebAPI - פרק 02: מהו JSON?](https://youtu.be/yut5P8Uh8HM)  
> **ענף Git:** `stage-02-json-serialization` — מוסיף לראשונה את שכבת השירות (`IProductApiService` + `MockProductApiService`) המדמה עבודה מול WebService (JSON ↔ C#) **ללא `HttpClient`**, תוך שמירה מלאה על Separation of Concerns.

---

## המטרה והזרימה

- **מה המשתמש מקבל:** מעבדת JSON אינטראקטיבית בתוך `ProductPage` המאפשרת להמיר אובייקט `Product` לטקסט JSON (`Serialize`), לטעון JSON מדומה הכולל שדות נוספים, ולהמיר טקסט JSON בחזרה לאובייקט C# (`Deserialize`).
- **הזרימה צעד אחר צעד:**
  1. המשתמש לוחץ על `Serialize`, `Deserialize` או **"טען מקומי"** ב־`ProductPage`.
  2. `ProductViewModel` אינו מבצע המרות JSON בעצמו — הוא פונה אך ורק אל הממשק `IProductApiService`.
  3. מחלקת השירות `MockProductApiService` מדמה תשובת JSON שמגיעה משרת, מבצעת `JsonSerializer.Serialize` / `Deserialize<Product>` עם `JsonSerializerDefaults.Web` ותגיות `[JsonPropertyName]`, ומחזירה אובייקט `Product` נקי ל־`ViewModel`.
- **מה בונים בקוד:** `Services/IProductApiService.cs`, `Services/MockProductApiService.cs`, הזרקת השירות ב־`MauiProgram.cs` (`RegisterServices`), ועדכון `ProductViewModel.cs` ובדיקות `JsonSerializationTests.cs`.

---

## 1. למה צריך JSON ומהי מחלקת `Service`? (הסבר מלא מאפס)

### למה JSON?
אובייקט C# חי בזיכרון של אפליקציית הטלפון, ואילו השרת עשוי להיות כתוב בשפה אחרת. לכן צריך פורמט טקסט משותף (**JSON — JavaScript Object Notation**):
- **Serialize (סריאליזציה):** המרה של אובייקט C# בזיכרון לטקסט JSON.
- **Deserialize (דה-סריאליזציה):** הכיוון ההפוך — קריאת טקסט JSON ובניית אובייקט C# מתאים.
- **חוקי הכתיב:** שמות מאפיינים ומחרוזות במרכאות כפולות (`"productName"`), מספרים וערכים בוליאניים ללא מרכאות (`129.99`, `true`), `{ }` לאובייקט, `[ ]` למערך, אין פסיק אחרי המאפיין האחרון, ושדות נוספים ב־JSON שאין להם מאפיין במחלקה מושמטים אוטומטית.

### מהי מחלקת `Service` ולמה אסור לשים סריאליזציה ב-`ViewModel`?
בארכיטקטורת MVVM נקייה (**Separation of Concerns — הפרדת תחומי אחריות**):
- ה־**`ViewModel`** אחראי **רק** על ניהול מצב המסך, פקודות (`ICommand`) והודעות למשתמש.
- מחלקת ה־**`Service`** אחראית על כל התקשורת עם מקורות נתונים חיצוניים, הדמיית שרת, והמרת הנתונים (`JSON <-> C#`).
כאשר מרכזים את הסריאליזציה ב־`MockProductApiService` מאחורי הממשק `IProductApiService`, נוכל בשלב 3 להחליף אותו ב־`ProductApiService` האמיתי (עם `HttpClient`) בלי שה־`ViewModel` יידע בכלל שמשהו השתנה!

---

## 2. תרשים זרימה וחלוקת אחריות (View ↔ ViewModel ↔ Mock Service)

```mermaid
sequenceDiagram
    actor User as משתמש
    participant View as ProductPage (View)
    participant VM as ProductViewModel (ViewModel)
    participant Svc as MockProductApiService (Service)

    User->>View: לוחץ על "Deserialize" או "טען מקומי"
    View->>VM: מפעיל Command
    VM->>Svc: קורא ל-GetProductAsync(id) או DeserializeProduct(json)
    Note over Svc: מדמה קבלת JSON מהשרת<br/>מריץ JsonSerializer.Deserialize עם [JsonPropertyName]
    Svc-->>VM: מחזיר אובייקט Product (או זורק JsonException בקלט פגום)
    VM-->>View: מעדכן ProductName, PriceText, StatusMessage / ErrorMessage
```

---

## 3. צילום מסך חי של שלב 2 (MAUI DevFlow)

![צילום מסך חי של שלב 2 — מעבדת JSON](../Images/Stage-02-JSON-Serialization-live.png)

---

## 4. פירוק חוזה השירות `IProductApiService` ומחלקת `MockProductApiService`

### מושגים חדשים והסבר לפני הקוד
הממשק `IProductApiService` מגדיר את **הפעולות (החוזה)** שכל שירות מוצרים חייב לספק ל־ViewModel. המחלקה `MockProductApiService` מממשת חוזה זה באמצעות מילון של מחרוזות JSON מדומות (`SimulatedServerResponses`) והמחלקה `JsonSerializer` עם `JsonSerializerDefaults.Web` (שמטפל ב־`camelCase` ובהתאמת אותיות גדולות/קטנות).

### איפה הקוד שייך ולמה
`LearnWEBAPI/Services/IProductApiService.cs` ו־`LearnWEBAPI/Services/MockProductApiService.cs` — שכבת ה־`Services` מבודדת את לוגיקת ה־JSON והדמיית השרת מה־ViewModel.

### שדות, תכונות ופעולות ב-`MockProductApiService`

| רכיב (`Member`) | סוג (`Field / Method`) | תפקיד במחלקה |
| :--- | :--- | :--- |
| `_jsonOptions` | `Field` (`JsonSerializerOptions`) | הגדרות `JsonSerializerDefaults.Web` + `WriteIndented = true` להמרת JSON |
| `SimulatedServerResponses` | `Field` (`Dictionary<int, string>`) | מאגר תשובות JSON מדומות המדמות תשובות שרת (כולל שדות נוספים) |
| `SerializeProduct(Product)` | `Method` (`string`) | ממיר אובייקט `Product` למחרוזת JSON מעוצבת |
| `DeserializeProduct(string)` | `Method` (`Product?`) | ממיר מחרוזת JSON לאובייקט `Product` (או `null` אם המחרוזת ריקה) |
| `GetSampleJsonWithExtraFields()` | `Method` (`string`) | מחזיר JSON לדוגמה הכולל שדות כמו `description`, `category`, `stock` |
| `GetProductAsync(int id)` | `Method` (`Task<Product?>`) | מדמה השהיית רשת (`Task.Delay`) וקריאת מוצר בודד מ־JSON |
| `GetProductsAsync(int length)` | `Method` (`Task<List<Product>>`) | מדמה קבלת מערך JSON של מוצרים והמרתו ל־`List<Product>` |

### השינוי הקטן בקוד

```csharp
public class MockProductApiService : IProductApiService
{
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    public string SerializeProduct(Product product)
    {
        return JsonSerializer.Serialize(product, _jsonOptions);
    }

    public Product? DeserializeProduct(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        return JsonSerializer.Deserialize<Product>(json, _jsonOptions);
    }

    public async Task<Product?> GetProductAsync(int id)
    {
        await Task.Delay(120);
        if (!SimulatedServerResponses.TryGetValue(id, out string? simulatedJson))
        {
            return null;
        }

        return DeserializeProduct(simulatedJson);
    }
}
```

---

## 5. חיבור `MockProductApiService` ל-`ProductViewModel` באמצעות DI

### מושגים חדשים והסבר לפני הקוד
ב־`MauiProgram.cs` אנו רושמים את `MockProductApiService` כ־`Singleton` עבור הממשק `IProductApiService`. ה־ViewModel מקבל את הממשק בבנאי וקורא לפעולותיו בלי לדעת דבר על `JsonSerializer`.

### שדות, תכונות ופעולות חדשות ב-`ProductViewModel` (שלב 2)

| רכיב (`Member`) | סוג (`Field / Property / Command`) | תפקיד במחלקה |
| :--- | :--- | :--- |
| `_productApiService` | `Field` (`IProductApiService`) | השירות המוזרק בבנאי שמבצע את פעולות ה־JSON |
| `JsonText` | `Property` (`string`) | טקסט ה־JSON המוצג לעריכה ובדיקה במסך |
| `SerializeProductCommand` | `ICommand` | מפעיל `_productApiService.SerializeProduct(...)` |
| `DeserializeProductCommand` | `ICommand` | מפעיל `_productApiService.DeserializeProduct(JsonText)` |
| `LoadSampleJsonWithExtraFieldsCommand` | `ICommand` | טוען JSON מדומה מהשירות לתוך `JsonText` |

### השינוי הקטן בקוד

```csharp
private void ExecuteSerializeProduct()
{
    ErrorMessage = string.Empty;
    Product currentProduct = new Product
    {
        Id = ProductId,
        ProductName = ProductName,
        Price = Price,
        Currency = Currency
    };

    JsonText = _productApiService.SerializeProduct(currentProduct);
    StatusMessage = "ה-MockProductApiService ביצע Serialize של Product למחרוזת JSON.";
}
```

---

## אימות ובדיקות לשלב 2

- ב־`LearnWebAPI.Tests/JsonSerializationTests.cs` נבדקים: `SerializeProduct`, התעלמות משדות נוספים ב־`DeserializeProduct`, זריקת `JsonException` על JSON פגום, והאצלת העבודה מ־`ProductViewModel` ל־`MockProductApiService`.
- **נקודת ביקורת לתלמיד:** מדוע הוצאנו את `JsonSerializer` מתוך `ProductViewModel` אל `MockProductApiService`, ומה מאפשר הממשק `IProductApiService` במעבר לשלב 3?
