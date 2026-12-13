# שלב 2 (ענף `stage-02-json-serialization`): מהו JSON? — `MockProductApiService` ו-Separation of Concerns

> **סרטון מלווה (אופציונלי לגיבוי):** [WebAPI - פרק 02: מהו JSON?](https://youtu.be/yut5P8Uh8HM)  
> **ענף Git:** `stage-02-json-serialization` — מוסיף את `IProductApiService` ו־`MockProductApiService` המדמה עבודה מול WebService (JSON ↔ C#) **ללא `HttpClient`**, תוך שמירה מלאה על Separation of Concerns.

---

## המטרה והזרימה

**מה תלמדו ותבנו בשלב זה:**  
מדריך זה מסביר מאפס מדוע מערכות שונות זקוקות לפורמט טקסט משותף (**JSON**), מהם חוקי הכתיב של JSON, מה ההבדל בין **Serialize** ל־**Deserialize**, ומדוע **אסור** לבצע סריאליזציה בתוך ה־`ViewModel` — אלא להפריד אותה למחלקת שירות ייעודית (`MockProductApiService`) המוזרקת באמצעות DI.

**זרימת העבודה בשלב 2:**
1. המשתמש לוחץ על `Serialize` או `Deserialize` או **"טען מוצר מקומי"** ב־`ProductPage`.
2. `ProductViewModel` **אינו מכיר** את `JsonSerializer`! הוא פונה אך ורק אל ממשק השירות `IProductApiService`.
3. `MockProductApiService` מדמה תשובת JSON שמגיעה משרת (כולל שדות נוספים כמו `description`, `category`, `stock`), מבצע `JsonSerializer.Serialize` / `Deserialize<Product>` עם `JsonSerializerDefaults.Web` ותגיות `[JsonPropertyName]`, ומחזיר ל־`ProductViewModel` אובייקט `Product` נקי.
4. בשלב 3 נחליף את `MockProductApiService` בשירות האמיתי `ProductApiService` (עם `HttpClient`) — **בלי לשנות את עקרון העבודה של ה־ViewModel**!

---

## 1. למה צריך JSON? (הסבר מלא מאפס)

אובייקט C# חי בזיכרון של אפליקציית הטלפון, ואילו השרת עשוי להיות כתוב ב־Python, Node.js או Java. הם אינם יכולים לשתף ישירות אובייקט בזיכרון — לכן צריך "שפה משותפת" להעברת נתונים:

- **הדימוי מהמועדון הבינלאומי:** פדרו (הלקוח — Client) מדבר ספרדית, ויינג (השרת — Server) מדברת יפנית. הנסיך והנסיכה מתרגמים דרך אנגלית (הפורמט המשותף באמצע):
  - **Serialize (סריאליזציה):** המרה של אובייקט C# בזיכרון לטקסט JSON שניתן לשלוח או לשמור.
  - **Deserialize (דה-סריאליזציה):** הכיוון ההפוך — קריאת טקסט JSON ובניית אובייקט C# עם אותם הערכים בדיוק.
- **חוקי הכתיב של JSON (JavaScript Object Notation):**
  1. שמות מאפיינים (מפתחות) ומחרוזות נכתבים תמיד ב**מרכאות כפולות** (`"productName": "Smart Watch"`).
  2. מספרים נכתבים **ללא מרכאות** (`"price": 129.99`), וכך גם `true`, `false`, `null`.
  3. פסיקים מפרידים בין מאפיינים, ו**אין פסיק אחרי המאפיין האחרון**.
  4. `{ }` מייצגים **אובייקט יחיד** (`Product`), ו־`[ ]` מייצגים **מערך / רשימה** (`List<Product>`).
  5. JSON מייצג נתונים בלבד — הוא **אינו** שולח בקשות רשת בעצמו!
  6. שדות נוספים ב־JSON שאין להם מאפיין תואם במחלקה (כמו `"stock": 120`) **מושמטים אוטומטית** בזמן `Deserialize`.

---

## 2. תרשים זרימה וחלוקת אחריות (Separation of Concerns)

שימו לב: `ProductViewModel` אחראי **רק** על מצב המסך, פקודות והודעות למשתמש. כל הטיפול ב־JSON נמצא בתוך `MockProductApiService`:

```mermaid
sequenceDiagram
    actor User as משתמש
    participant View as ProductPage (View)
    participant VM as ProductViewModel (ViewModel)
    participant Svc as MockProductApiService (Service)

    User->>View: לוחץ על "Deserialize" או "טען מוצר"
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

## 4. מימוש `MockProductApiService` ורישום ב-DI

**הסבר לפני קוד:**  
הגדרת `IProductApiService` ו־`MockProductApiService` בתיקיית `Services/` שומרת על Separation of Concerns: ה־ViewModel אינו מייבא כלל את `System.Text.Json`. ההגדרה `JsonSerializerDefaults.Web` מתאימה שמות ב־`camelCase` ובלי תלות באותיות גדולות/קטנות, ותגיות `[JsonPropertyName]` על `Product` מבטיחות מיפוי מפורש.

**קובץ:** `LearnWEBAPI/Services/MockProductApiService.cs` (מקטע מרכזי)

```csharp
public class MockProductApiService : IProductApiService
{
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    public string SerializeProduct(Product product)
        => JsonSerializer.Serialize(product, _jsonOptions);

    public Product? DeserializeProduct(string json)
        => string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<Product>(json, _jsonOptions);

    public async Task<Product?> GetProductAsync(int id)
    {
        await Task.Delay(120); // הדמיית השהיית שרת ללא HttpClient
        return SimulatedServerResponses.TryGetValue(id, out string? simulatedJson)
            ? DeserializeProduct(simulatedJson)
            : null;
    }
}
```

**רישום ב-DI (`LearnWEBAPI/MauiProgram.cs`):**

```csharp
private static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
{
    builder.Services.AddSingleton<IProductApiService, MockProductApiService>();
    return builder;
}
```

---

## אימות ובדיקות לשלב 2

- ב־`LearnWebAPI.Tests/JsonSerializationTests.cs` נבדקים: `SerializeProduct` עם `[JsonPropertyName]`, התעלמות משדות נוספים ב־`DeserializeProduct`, זריקת `JsonException` על JSON פגום, והאצלת העבודה מ־`ProductViewModel` ל־`MockProductApiService`.
- **נקודת ביקורת לתלמיד:** מדוע הוצאנו את `JsonSerializer` מתוך `ProductViewModel` אל `MockProductApiService`, ומה מרוויחים מכך כשעוברים לשלב 3?
