# שלב 2 (ענף `stage-02-json-serialization`): מהו JSON? — Serialize ו-Deserialize

> **סרטון מלווה:** [WebAPI - פרק 02: מהו JSON?](https://youtu.be/yut5P8Uh8HM)  
> **תיעוד ה-API של הסדרה:** [תיעוד JSONMockAPI](https://jsonmockapi.com/docs/)  
> **ענף Git:** `stage-02-json-serialization` (מתבסס על `main`, מוסיף המרת JSON בלבד — עדיין ללא `HttpClient` וללא בקשת רשת).

---

## המטרה והזרימה

**מה המשתמש מקבל בשלב זה:**  
"מעבדת JSON" אינטראקטיבית ישירות בתוך `ProductPage`, המאפשרת להמיר את אובייקט ה־`Product` שבאפליקציה למחרוזת JSON (`Serialize`), לערוך את ה־JSON או לטעון JSON עם שדות נוספים, ולהמיר אותו בחזרה לאובייקט C# (`Deserialize`) — כדי להבין לעומק את מעגל ההמרה לפני שליחת בקשת הרשת הראשונה.

**זרימת העבודה בשלב 2:**
1. המשתמש לוחץ על `Serialize` כדי להפוך את אובייקט ה־`Product` שבאפליקציה לטקסט JSON בפורמט `camelCase`.
2. המשתמש בוחן את ההתאמה בין `ProductName` (ב־C#) ל־`"productName"` (ב־JSON).
3. המשתמש לוחץ על `טען JSON לדוגמה עם שדות נוספים` ולאחר מכן על `Deserialize`, ורואה כיצד שדות שאין להם מאפיין ב־`Product` (כגון `description` ו־`stock`) מושמטים אוטומטית.
4. אם ה־JSON פגום או שטיפוס הערך אינו תואם, `JsonException` נתפס ומוצגת הודעת שגיאה ברורה מבלי שהאפליקציה תקרוס.

**מה נבנה בקוד בשלב 2:**
- הגדרות `JsonSerializerOptions(JsonSerializerDefaults.Web)` בתוך `ViewModels/ProductViewModel.cs`.
- פקודות `SerializeProductCommand`, `DeserializeProductCommand` (עם `CanExecute`) ו־`LoadSampleJsonWithExtraFieldsCommand`.
- כרטיס מעבדת JSON ב־`Views/ProductPage.xaml`.
- בדיקות יחידה חדשות ב־`LearnWebAPI.Tests/JsonSerializationTests.cs`.

---

## הדימוי מהסרטון: פדרו, יינג, והשפה המשותפת

כדי ששתי מערכות שונות (למשל אפליקציית C# ושרת בשפה אחרת) יוכלו להעביר נתונים, הן זקוקות לפורמט טקסט משותף:

| כיוון | פעולה ב-C# | משמעות |
| :--- | :--- | :--- |
| אובייקט C# ← טקסט JSON | `JsonSerializer.Serialize(product, _jsonOptions)` | המרת אובייקט בזיכרון למחרוזת טקסט שאפשר לשלוח או לשמור |
| טקסט JSON ← אובייקט C# | `JsonSerializer.Deserialize<Product>(json, _jsonOptions)` | קריאת טקסט JSON ובניית אובייקט `Product` חדש עם אותם הערכים |

> **כללי JSON חיוניים:** שמות מאפיינים ומחרוזות במרכאות כפולות (`"productName"`), מספרים ללא מרכאות (`129.99`), פסיקים מפרידים ואין פסיק אחרי המאפיין האחרון, `{ }` מייצגים אובייקט ו־`[ ]` מייצגים מערך.

---

## הדמיה ויזואלית של מסך שלב 2

*(מודל HTML ויזואלי להמחשת מעבדת ה-JSON בשלב 2)*

![סקירת מסך שלב 2 — מעבדת JSON](../Images/Stage-02-JSON-Serialization-overview.png)

---

## צעד 1: הגדרת `JsonSerializerOptions` עם `JsonSerializerDefaults.Web`

**הסבר לפני קוד:**  
ב־C# מקובל לכתוב שמות מאפיינים ב־`PascalCase` (למשל `ProductName`), בעוד ב־Web API וב־JSON מקובל `camelCase` (`productName`). במקום לכתוב התאמה ידנית לכל שדה, אנו מעבירים ל־`JsonSerializerOptions` את `JsonSerializerDefaults.Web`, אשר:
1. ממיר מאפיינים ל־`camelCase` בזמן `Serialize`.
2. מאפשר התאמת שמות בלי תלות באותיות גדולות/קטנות (`PropertyNameCaseInsensitive = true`) בזמן `Deserialize`.

**קובץ:** `LearnWEBAPI/ViewModels/ProductViewModel.cs`

```csharp
private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
{
    WriteIndented = true
};
```

---

## צעד 2: מימוש `Serialize` ו-`Deserialize` עם בדיקת `null` ו-`JsonException`

**הסבר לפני קוד:**  
בעת `Deserialize<Product>`, התוצאה עלולה להיות `null` (למשל עבור הטקסט `"null"`), וטקסט פגום או ערך מטיפוס לא מתאים (כמו מחרוזת במקום מספר בשדה `price`) יזרוק `JsonException`. לכן אנו עוטפים את ההמרה ב־`try / catch` ובודקים `if (product == null)` לפני עדכון המסך.

![בלוק מעבדת JSON](../Images/Stage-02-JSON-Serialization-block3-json-lab.png)

**קובץ:** `LearnWEBAPI/ViewModels/ProductViewModel.cs`

```csharp
private void ExecuteSerializeProduct()
{
    ErrorMessage = string.Empty;
    var currentProduct = new Product
    {
        Id = ProductId,
        ProductName = ProductName,
        Price = Price,
        Currency = Currency
    };

    JsonText = JsonSerializer.Serialize(currentProduct, _jsonOptions);
    StatusMessage = "בוצעה סריאליזציה (Serialize) של אובייקט Product למחרוזת JSON (ללא בקשת רשת).";
    ResponseText = JsonText;
}

private void ExecuteDeserializeProduct()
{
    ErrorMessage = string.Empty;
    try
    {
        var product = JsonSerializer.Deserialize<Product>(JsonText, _jsonOptions);
        if (product == null)
        {
            ErrorMessage = "תוצאת ה-Deserialize היא null — לא ניתן היה לבנות אובייקט Product.";
            return;
        }

        ApplyProductToDisplay(product);
        StatusMessage = "בוצעה דה-סריאליזציה (Deserialize) בהצלחה!";
    }
    catch (JsonException ex)
    {
        ErrorMessage = $"שגיאת JSON (טקסט פגום או טיפוס לא תואם): {ex.Message}";
    }
}
```

---

## אימות ובדיקות לשלב 2

- **בדיקות יחידה (`LearnWebAPI.Tests/JsonSerializationTests.cs`):** מאמתות `camelCase` ב־`Serialize`, התעלמות משדות נוספים ב־`Deserialize`, תפיסת `JsonException` בקלט פגום, ו־`CanExecute` של `DeserializeProductCommand`.
- **נקודת ביקורת לתלמיד:** האם `JsonSerializer.Serialize` שולח בקשת רשת לשרת? מה יקרה אם ב־JSON מהשרת יש שדה בשם `"stock": 120` שאינו קיים במחלקה `Product`?
