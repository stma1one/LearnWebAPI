# שלב 5 (ענף `stage-05-http-put-delete`): פעולות עדכון ומחיקה — `PUT`, `DELETE` ובטיחות משתמש

> **סרטון מלווה (אופציונלי לגיבוי):** [WebAPI - פרק 05: פעולות עדכון ומחיקה](https://youtu.be/1epzfzE5fwQ)  
> **ענף Git:** `stage-05-http-put-delete` — משלים את מעגל ה־CRUD המלא (`GET`, `POST`, `PUT`, `DELETE`), מוסיף `IDialogService` (`DisplayAlertAsync`) לאישור מחיקה, ומעדכן את הרשימה רק לאחר הצלחת השרת.

---

## המטרה והזרימה

**מה תלמדו ותבנו בשלב זה:**  
כיצד לעדכן מוצר קיים (`PUT products/{id}`) ולמחוק מוצר (`DELETE products/{id}`), מה ההבדל בין `PUT` ל־`POST` ובין `PUT` ל־`DELETE` מבחינת גוף הבקשה, מדוע חובה לבקש אישור לפני מחיקה, ומדוע לעולם לא מוחקים או מעדכנים פריט מהמסך לפני שהשרת אישר שהפעולה הצליחה.

---

## 1. סיכום 4 פעולות ה-CRUD ב-REST

| שיטת HTTP | פעולה | כתובת דוגמה | האם יש גוף בקשה (`Serialize`)? | מתודה ב-`HttpClient` |
| :--- | :--- | :--- | :--- | :--- |
| **`GET`** | קריאה | `products/1` | לא | `GetAsync` |
| **`POST`** | יצירה חדשה | `products` | כן (אובייקט חדש כ־JSON) | `PostAsync` |
| **`PUT`** | עדכון קיים | `products/1` | כן (האובייקט **המלא** כ־JSON) | `PutAsync` |
| **`DELETE`** | מחיקה | `products/1` | **לא** (הכתובת אומרת מה למחוק) | `DeleteAsync` |

---

## 2. תרשים זרימה וחלוקת אחריות ב-PUT וב-DELETE

```mermaid
sequenceDiagram
    actor User as משתמש
    participant View as ProductPage (View)
    participant VM as ProductViewModel (ViewModel)
    participant Dlg as DialogService (DisplayAlertAsync)
    participant Svc as ProductApiService (Service)
    participant API as fake.jsonmockapi.com (WebAPI)

    User->>View: לוחץ "מחק מוצר (DELETE)"
    View->>VM: DeleteProductCommand
    VM->>Dlg: await ConfirmAsync("אישור מחיקה", ...)
    Dlg-->>VM: true (או false -> עצירה מידית ללא בקשת רשת)
    VM->>VM: IsLoading = true
    VM->>Svc: await DeleteProductAsync(id)
    Note over Svc: אין Serialize ואין גוף בקשה!
    Svc->>API: HTTP DELETE /products/1
    API-->>Svc: 200 OK {"message":"Deleted Successfully"}
    Svc-->>VM: מחזיר Raw JSON
    VM->>VM: מסיר מהרשימה Products רק אחרי הצלחה (ב-404/500 הרשימה לא משתנה!)
    VM-->>View: מעדכן CollectionView + ResponseText
```

---

## 3. צילום מסך חי של שלב 5 (MAUI DevFlow)

![צילום מסך חי של שלב 5 — HTTP PUT & DELETE](../Images/Stage-05-HTTP-PUT-DELETE-live.png)

---

## 4. מימוש `UpdateProductAsync`, `DeleteProductAsync` ו-`IDialogService`

**הסבר לפני קוד:**  
- ב־**`PUT`**: הכתובת (`products/{id}`) מציינת *איזה* מוצר לעדכן, והגוף (`StringContent` עם המוצר המלא) מציין *מה* הוא צריך להיות.
- ב־**`DELETE`**: אין צורך להכין נתונים להמרה ולכן אין `Serialize` ואין `StringContent` — רק `DeleteAsync($"products/{id}")`.
- **אישור מחיקה ב־MVVM נקי:** במקום לקרוא ל־`DisplayAlertAsync` ישירות מתוך `ViewModel`, עוטפים אותו ב־`IDialogService` (`DialogService` רשום כ־Singleton ב־DI). כך ניתן לבדוק ביחידות (Unit Tests) גם את תרחיש האישור וגם את תרחיש הביטול.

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

## אימות ובדיקות לשלב 5

- ב־`ProductApiServiceTests.cs` וב־`ProductViewModelTests.cs` מאומתים: `PUT` עם גוף מלא, `DELETE` ללא גוף (`Content == null`), ביטול בדיאלוג אינו שולח בקשה, וכשלון `404` משאיר את הרשימה `Products` שלמה ללא שינוי.
- **נקודת ביקורת לתלמיד:** מה ההבדל בין `PUT` ל־`DELETE` מבחינת גוף הבקשה, ומה צריך לקרות לרשימה שעל המסך אם בקשת המחיקה החזירה קוד `500`?
