# שלב 4 (ענף `stage-04-http-post`): מהאפליקציה לשרת — `POST`, `StringContent`, `ProductResponse` ושגיאות רשת

> **סרטון מלווה (אופציונלי לגיבוי):** [WebAPI - פרק 04: מהאפליקציה לשרת](https://youtu.be/0ilheFP89Ng)  
> **ענף Git:** `stage-04-http-post` — מוסיף שליחת מוצר חדש (`HTTP POST`), מחלקת תגובה `ProductResponse` עם `[JsonPropertyName]`, טיפול מלא בקודי שגיאה (`401`, `404`, `500`), והיכרות עם מתודות העזר `GetFromJsonAsync` ו־`PostAsJsonAsync`.

---

## המטרה והזרימה

**מה תלמדו ותבנו בשלב זה:**  
עד עכשיו רק קיבלנו מידע מהשרת (`GET`). כעת נהפוך את הכיוון ונשלח מוצר חדש מהאפליקציה אל השרת (`POST`). נלמד כיצד להכין גוף בקשה עם `StringContent`, מדוע מגדירים מחלקת תגובה נפרדת (`ProductResponse`), וכיצד להתמודד עם כל סוגי התקלות ברשת בלי לתקוע את ממשק המשתמש.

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

## 3. הכנת גוף הבקשה (`StringContent`) ושליחת `PostAsync`

**הסבר לפני קוד:**  
בבקשת `POST` אנו שולחים נתונים אל השרת, ולכן יש להפוך תחילה את אובייקט ה־`Product` למחרוזת JSON (`Serialize`), ולארוז אותה ב־`StringContent` עם שני פרטים קריטיים:
1. **`Encoding.UTF8`** — קידוד הטקסט (תומך בעברית, אנגלית וכל התווים הבינלאומיים).
2. **`"application/json"`** — כותרת `Content-Type` שאומרת לשרת שגוף הבקשה הוא JSON.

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

## 4. מחלקת התגובה `ProductResponse`, שגיאות רשת ומתודות קיצור

- **למה צריך `ProductResponse`?** איננו מניחים שהשרת מחזיר תמיד את אותו המבנה בדיוק ששלחנו (למשל השרת עשוי להוסיף `id`, חותמת זמן או שדות אקראיים). מחלקת תגובה בנויה לפי מבנה ה־JSON שהשרת מחזיר, עם `[JsonPropertyName]` על כל שדה.
- **קודי שגיאה נפוצים שצריך להכיר:**
  - `401 Unauthorized` — חסרה הזדהות תקפה או פג תוקף האסימון.
  - `404 Not Found` — הנתיב או המשאב המבוקש אינו קיים בשרת.
  - `500 Internal Server Error` — תקלה פנימית בצד השרת.
  - **חשוב:** `await` מאפשר המתנה אסינכרונית, אך אינו מבטיח שהבקשה הצליחה! לכן תמיד עוטפים ב־`try / catch / finally` ומכבים `IsLoading = false` ב־`finally`.
- **מתודות קיצור (`System.Net.Http.Json`):** לאחר שמבינים את השלבים המפורשים, ניתן בקוד אמיתי להשתמש גם ב־`GetFromJsonAsync<Product>("products/1")` וב־`PostAsJsonAsync("products", product)`. הקוד מתקצר, אך אותם שלבי תקשורת והמרת JSON מתבצעים מתחת לפני השטח.

---

## אימות ובדיקות לשלב 4

- ב־`ProductApiServiceTests.cs` וב־`ProductViewModelTests.cs` מאומתים: שליחת `POST products`, פענוח `ProductResponse`, שגיאת `500` ואיפוס `IsLoading = false`, ותנאי `CanExecute`.
- **נקודת ביקורת לתלמיד:** יש לנו אובייקט `Product` ורוצים לשלוח אותו ב־`POST` — באיזו פעולה נשתמש (`Serialize` או `Deserialize`), ולמה מעבירים `"application/json"` ל־`StringContent`?
