# שלב 5 (ענף `stage-05-http-put-delete`): פעולות עדכון ומחיקה — `PUT`, `DELETE` ושירות אישור (`DialogService`)

> **סרטון מלווה (אופציונלי לגיבוי):** [WebAPI - פרק 05: פעולות עדכון ומחיקה](https://youtu.be/1epzfzE5fwQ)  
> **ענף Git:** `stage-05-http-put-delete` — משלים את מעגל ה־CRUD המלא (`GET`, `POST`, `PUT`, `DELETE`), מוסיף `IDialogService` (`DisplayAlertAsync`) לאישור מחיקה, ומעדכן את הרשימה רק לאחר הצלחת השרת.

---

## המטרה והזרימה

- **מה המשתמש מקבל:** יכולת מלאה לעדכן מוצר קיים (`PUT products/{id}`) ולמחוק מוצר (`DELETE products/{id}`) מול השרת, עם בקשת אישור לפני מחיקה ושמירת שלמות הרשימה במקרה של שגיאת שרת.
- **הזרימה צעד אחר צעד:**
  1. לעדכון (`PUT`): בוחרים מוצר, עורכים את השדות ולוחצים **"עדכן קיים (PUT)"** — `ProductApiService.UpdateProductAsync` שולח את המוצר המלא כ־JSON לכתובת `products/{id}`.
  2. למחיקה (`DELETE`): לוחצים **"מחק מוצר (DELETE)"** — נפתח דיאלוג אישור (`DialogService.ConfirmAsync`). רק באישור המשתמש נשלחת `DeleteProductAsync(id)` ללא גוף בקשה.
  3. רק לאחר הצלחת השרת המסך והרשימה `Products` מתעדכנים; בשגיאה (`404`/`500`) הרשימה נשארת שלמה.
- **מה בונים בקוד:** `UpdateProductAsync` ו־`DeleteProductAsync` ב־`ProductApiService`, שירות `IDialogService` / `DialogService`, פקודות `UpdateProductCommand` ו־`DeleteProductCommand` ב־`ProductViewModel`, ובדיקות CRUD מלאות.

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
    participant Dlg as DialogService (Service)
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

## 4. פירוק פעולות `PUT` ו-`DELETE` ב-`ProductApiService`

### מושגים חדשים והסבר לפני הקוד
ב־`PUT` הכתובת (`products/{id}`) מציינת *איזה* מוצר לעדכן, והגוף (`StringContent` עם האובייקט המלא) מציין *מה* הוא צריך להיות. ב־`DELETE` הכתובת לבדה מספיקה, ולכן אין `Serialize` ואין גוף בקשה.

### פעולות שנוספו ל-`ProductApiService` (שלב 5)

| רכיב (`Member`) | סוג (`Method`) | תפקיד במחלקה |
| :--- | :--- | :--- |
| `UpdateProductAsync(int id, Product)` | `Task<string>` | ממיר את המוצר המלא ל־JSON ושולח `PUT products/{id}` |
| `DeleteProductAsync(int id)` | `Task<string>` | שולח `DELETE products/{id}` ללא גוף בקשה ומחזיר את הודעת השרת |

### השינוי הקטן בקוד

```csharp
public async Task<string> UpdateProductAsync(int id, Product product)
{
    string json = JsonSerializer.Serialize(product, _jsonOptions);
    using StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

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

## 5. פירוק שירות האישור `DialogService`

### מושגים חדשים והסבר לפני הקוד
מחיקה היא פעולה רגישה. כדי שנוכל להציג למשתמש חלון אישור (`DisplayAlertAsync` של .NET 10 MAUI) בלי לקשור את ה־ViewModel ישירות ל־UI, אנו יוצרים שירות `IDialogService` / `DialogService` הרשום כ־Singleton ב־DI.

### שדות ופעולות ב-`DialogService`

| רכיב (`Member`) | סוג (`Method`) | תפקיד במחלקה |
| :--- | :--- | :--- |
| `ConfirmAsync(title, message, accept, cancel)` | `Task<bool>` | מציג חלון אישור `DisplayAlertAsync` ומחזיר `true` אם המשתמש אישר |

### השינוי הקטן בקוד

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

- ב־`ProductApiServiceTests.cs` וב־`ProductViewModelTests.cs` מאומתים: `PUT` עם גוף מלא, `DELETE` ללא גוף (`Content == null`), ביטול בדיאלוג אינו שולח בקשה, וכשלון `404` משאיר את הרשימה `Products` שלמה ללא שינוי.
- **נקודת ביקורת לתלמיד:** מה ההבדל בין `PUT` ל־`DELETE` מבחינת גוף הבקשה, ומה צריך לקרות לרשימה שעל המסך אם בקשת המחיקה החזירה קוד `500`?
