# שלב 5 (ענף `stage-05-http-put-delete`): פעולות עדכון ומחיקה — `PUT` ו-`DELETE`

> **סרטון מלווה:** [WebAPI - פרק 05: פעולות עדכון ומחיקה](https://youtu.be/1epzfzE5fwQ)  
> **תיעוד ה-API של הסדרה:** [תיעוד JSONMockAPI](https://jsonmockapi.com/docs/)  
> **ענף Git:** `stage-05-http-put-delete` (משלים את מעגל ה־CRUD המלא: `GET`, `POST`, `PUT`, `DELETE`, כולל חלון אישור לפני מחיקה באמצעות `DisplayAlertAsync`).

---

## המטרה והזרימה

**מה המשתמש מקבל בשלב זה:**  
יכולת מלאה לעדכן מוצר קיים (`PUT products/{id}`) ולמחוק מוצר (`DELETE products/{id}`) מול השרת, עם שני כללי בטיחות חשובים של אפליקציות אמיתיות:
1. לפני מחיקה תמיד מבקשים מהמשתמש אישור מפורש (`DisplayAlertAsync` דרך `IDialogService`).
2. המסך והרשימה מתעדכנים **רק לאחר שהשרת החזיר הצלחה** — אם השרת החזיר שגיאה (`404` או `500`), מציגים הודעה ברורה ומשאירים את הרשימה ללא שינוי.

**זרימת העבודה בשלב 5:**
1. המשתמש בוחר מוצר לעריכה, משנה פרטים ולוחץ על **"עדכן קיים (PUT)"**.
2. `ProductApiService.UpdateProductAsync(id, product)` ממיר את המוצר המלא ל־JSON ושולח `PutAsync($"products/{id}", content)`. הכתובת אומרת *איזה* מוצר, והגוף אומר *מה* הוא צריך להיות.
3. בלחיצה על **"מחק מוצר (DELETE)"**, נפתח דיאלוג אישור. רק אם המשתמש מאשר, נשלחת בקשת `DeleteAsync($"products/{id}")` **ללא `Serialize` וללא גוף בקשה**.
4. בהצלחה מתקבל קוד `200` והודעה `{"message":"Deleted Successfully"}`, והפריט מוסר מ־`Products`.

**מה נבנה בקוד בשלב 5:**
- `Services/ProductApiService.cs`: מתודות `UpdateProductAsync(int id, Product product)` ו־`DeleteProductAsync(int id)`.
- `Services/IDialogService.cs` ו־`Services/DialogService.cs`: שירות אישור משתמש המבוסס על `DisplayAlertAsync`.
- `ViewModels/ProductViewModel.cs`: פקודות `UpdateProductCommand` ו־`DeleteProductCommand`.
- `LearnWebAPI.Tests/`: בדיקות `PUT`, `DELETE`, ביטול אישור, ושימור הרשימה בעת שגיאת `404`.

---

## סיכום ארבע שיטות ה-HTTP בסדרה

| שיטת HTTP | תפקיד | נתיב דוגמה | האם יש גוף בקשה (`Serialize`)? | מתודה ב-`HttpClient` |
| :--- | :--- | :--- | :--- | :--- |
| **`GET`** | קריאת מידע | `products/1` | לא | `GetAsync` |
| **`POST`** | יצירת מוצר חדש | `products` | כן (`StringContent`) | `PostAsync` |
| **`PUT`** | עדכון מוצר קיים | `products/1` | כן (המוצר המלא כ־JSON) | `PutAsync` |
| **`DELETE`** | מחיקת מוצר | `products/1` | לא (אין צורך ב־`Serialize`) | `DeleteAsync` |

---

## הדמיה ויזואלית של מסך שלב 5

*(מודל HTML ויזואלי להמחשת כפתורי CRUD המלאים ותשובת המחיקה בשלב 5)*

![סקירת מסך שלב 5 — HTTP PUT & DELETE](../Images/Stage-05-HTTP-PUT-DELETE-overview.png)

---

## צעד 1: הוספת `UpdateProductAsync` ו-`DeleteProductAsync` ב-`ProductApiService`

**הסבר לפני קוד:**  
שימו לב להבדל המרכזי בין `PUT` ל־`DELETE`: ב־`PUT` אנו שולחים את האובייקט המלא לאחר `Serialize` בתוך `StringContent` לנתיב `products/{id}`. ב־`DELETE` הכתובת לבדה (`products/{id}`) מספיקה כדי לציין מה למחוק — ולכן אין כלל `Serialize`!

![בלוק פעולות CRUD](../Images/Stage-05-HTTP-PUT-DELETE-block2-crud-actions.png)

**קובץ:** `LearnWEBAPI/Services/ProductApiService.cs`

```csharp
public async Task<string> UpdateProductAsync(int id, Product product)
{
    string json = JsonSerializer.Serialize(product, _jsonOptions);
    using var content = new StringContent(json, Encoding.UTF8, "application/json");

    HttpResponseMessage response = await _httpClient.PutAsync($"products/{id}", content);
    response.EnsureSuccessStatusCode();
    return await response.Content.ReadAsStringAsync();
}

public async Task<string> DeleteProductAsync(int id)
{
    HttpResponseMessage response = await _httpClient.DeleteAsync($"products/{id}");
    response.EnsureSuccessStatusCode();
    return await response.Content.ReadAsStringAsync();
}
```

---

## צעד 2: אישור משתמש לפני מחיקה ועדכון מאובטח של הרשימה

**הסבר לפני קוד:**  
מחיקה היא פעולה רגישה. אנו מזריקים `IDialogService` (העוטף את `DisplayAlertAsync` של .NET 10 MAUI) לתוך `ProductViewModel`. אם המשתמש לוחץ "ביטול" — לא נשלחת בקשת רשת. אם השרת מחזיר שגיאה (`404` או `500`) — הרשימה נשארת שלמה ומוצגת הודעת שגיאה.

**קובץ:** `LearnWEBAPI/ViewModels/ProductViewModel.cs`

```csharp
bool confirmed = await _dialogService.ConfirmAsync(
    "אישור מחיקה",
    $"האם למחוק את המוצר #{idToDelete} ({nameToDelete})?",
    "מחק",
    "ביטול");

if (!confirmed)
{
    StatusMessage = "המחיקה בוטלה על ידי המשתמש.";
    return;
}
```

---

## אימות ובדיקות לשלב 5

- **בדיקות שירות (`ProductApiServiceTests.cs`):** מאמתות `PUT products/1` עם גוף JSON מלא ו־`DELETE products/1` ללא גוף בקשה (`Content == null`).
- **בדיקות ViewModel (`ProductViewModelTests.cs`):** מאמתות שביטול בדיאלוג אינו שולח בקשה, שאישור + הצלחה מסיר מהרשימה, ושקוד `404` משאיר את הרשימה ללא שינוי.
- **נקודת ביקורת לתלמיד:** מדוע ב־`DELETE` אין צורך ב־`JsonSerializer.Serialize`, ומה ההבדל בין `POST` ל־`PUT` מבחינת הכתובת והמטרה?
