# שלב 7 (ענף `stage-07-image-upload`): שליחת תמונה לשרת (`MultipartFormDataContent`, `StreamContent` ו-`MediaPicker`)

> **ענף Git:** `stage-07-image-upload` — מוסיף מסך העלאת תמונה (`ImageUploadPage`), בחירת תמונה מהמכשיר או תמונת דוגמה, ושליחת קובץ בינארי + טקסט בבקשת `HTTP POST` מסוג `multipart/form-data`.

---

## המטרה והזרימה

- **מה המשתמש מקבל:** מסך חדש (`ImageUploadPage`) המאפשר לבחור תמונה מהגלריה במכשיר (או לטעון תמונת דוגמה), לראות תצוגה מקדימה ואת גודל הקובץ, להוסיף תיאור טקסטואלי, ולשלוח את התמונה לשרת בבקשת `POST` מסוג `multipart/form-data`.
- **הזרימה צעד אחר צעד:**
  1. המשתמש לוחץ על **"בחר תמונה מהמכשיר"** (`PickPhotosAsync`) או על **"טען תמונת דוגמה"**.
  2. `ImageUploadService` קורא את הקובץ למערך בתים (`byte[]`) ומחזיר `ImageSelection` (`FileName`, `ContentType`, `Bytes`) אל `ImageUploadViewModel`.
  3. המשתמש מזין תיאור ולוחץ על **"שלח תמונה לשרת"** (`CanUploadImage()` מוודא שנבחרה תמונה ושהתיאור אינו ריק).
  4. `ImageUploadService.UploadImageAsync` אורז את התמונה ב־`StreamContent` ואת התיאור ב־`StringContent` בתוך `MultipartFormDataContent`, ושולח `POST` לשרת (`https://httpbin.org/post`).
- **מה בונים בקוד:** `Models/ImageUploadModels.cs`, `Services/APIConfig.cs` (`ImageUploadUrl`), `Services/IImageUploadService.cs`, `Services/ImageUploadService.cs`, `ViewModels/ImageUploadViewModel.cs`, `Views/ImageUploadPage.xaml`, רישום ב־`MauiProgram.cs` וב־`AppShell.xaml`, ובדיקות `ImageUploadTests.cs`.

---

## 1. למה לא שולחים תמונה ב-JSON רגיל? (`application/json` מול `multipart/form-data`)

עד שלב 6 שלחנו טקסט בלבד (`Product`, `LoginRequest`) בפורמט `application/json`. תמונות וקבצים הם **נתונים בינאריים** (מערך בתים `byte[]`) שיכולים לשקול מגה־בייטים רבים.

| שיטת שליחה | `Content-Type` | מתי משתמשים? | מחלקות ב-C# |
| :--- | :--- | :--- | :--- |
| **JSON** | `application/json` | נתונים טקסטואליים/מובנים (מוצר, משתמש, התחברות) | `JsonSerializer` + `StringContent` |
| **Multipart Form** | `multipart/form-data` | שליחת **קובץ בינארי** (תמונה, PDF, אודיו) יחד עם שדות טקסט באותה בקשה | `MultipartFormDataContent` + `StreamContent` |

> **למה הוספנו את `APIConfig.ImageUploadUrl`?** שירות `fake.jsonmockapi.com` תומך ב־`application/json` בלבד (ומחזיר `415 Unsupported Media Type` לבקשות קובץ), ולכן להדגמת העלאת תמונה חיה אנו שולחים ל־`https://httpbin.org/post` שמחזיר `200 OK` עם פרטי הקובץ שהתקבל.

---

## 2. תרשים זרימה וחלוקת אחריות בהעלאת תמונה

```mermaid
sequenceDiagram
    actor User as משתמש
    participant View as ImageUploadPage (View)
    participant VM as ImageUploadViewModel (ViewModel)
    participant Svc as ImageUploadService (Service)
    participant API as Upload Endpoint (WebAPI)

    User->>View: בוחר תמונה (PickImage / LoadSample)
    View->>VM: PickImageCommand / LoadSampleImageCommand
    VM->>Svc: await PickImageFromDeviceAsync() / LoadSampleImageAsync()
    Svc-->>VM: ImageSelection (FileName, ContentType, Bytes)
    VM-->>View: מציג תצוגה מקדימה (PreviewImage) ומאפשר UploadImageCommand
    User->>View: מזין תיאור ולוחץ "שלח תמונה לשרת"
    View->>VM: UploadImageCommand (IsLoading = true)
    VM->>Svc: await UploadImageAsync(selectedImage, description)
    Svc->>Svc: אורז StreamContent + StringContent בתוך MultipartFormDataContent
    Svc->>API: HTTP POST (Content-Type: multipart/form-data)
    API-->>Svc: 200 OK + JSON Response
    Svc-->>VM: ImageUploadResult (IsSuccess, RawJson)
    VM-->>View: מעדכן StatusMessage + ResponseText + finally { IsLoading = false }
```

---

## 3. צילום מסך חי של שלב 7 (MAUI DevFlow)

![צילום מסך חי של מסך העלאת תמונה ImageUploadPage](../Images/Stage-07-Image-Upload-live.png)

---

## 4. פירוק המודלים ב-`ImageUploadModels.cs`

### מושגים חדשים והסבר לפני הקוד
כדי לשמור על הפרדת שכבות נקייה, אנו מפרידים בין:
1. **`ImageSelection`** — חבילת הנתונים של התמונה שנבחרה (`FileName`, `ContentType`, `Bytes`).
2. **`ImageUploadResponse`** — מודל תשובת ה־JSON מהשרת עם תגיות `[JsonPropertyName]`.
3. **`ImageUploadResult`** — תוצאה מובנית שהשירות מחזיר ל־ViewModel (`IsSuccess`, `StatusCode`, `Data`, `RawJson`, `ErrorMessage`).

### שדות ותכונות ב-`ImageUploadResponse`

| רכיב (`Member`) | סוג (`Property`) | תפקיד במחלקה |
| :--- | :--- | :--- |
| `Url` | `string` | כתובת היעד שקיבלה את הבקשה (`[JsonPropertyName("url")]`) |
| `Origin` | `string` | כתובת הלקוח כפי שנקלטה בשרת (`[JsonPropertyName("origin")]`) |

### השינוי הקטן בקוד

```csharp
using System.Text.Json.Serialization;

public class ImageUploadResponse
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("origin")]
    public string Origin { get; set; } = string.Empty;
}
```

---

## 5. פירוק מחלקת השירות `ImageUploadService`

### מושגים חדשים והסבר לפני הקוד
`ImageUploadService` (המממשת את `IImageUploadService`) מרכזת את כל העבודה עם בחירת קובץ (`MediaPicker.Default.PickPhotosAsync`) ואת בניית בקשת ה־`MultipartFormDataContent`. לכל חלק בינארי מצרפים `MediaTypeHeaderValue` (למשל `image/png` או `image/jpeg`) כדי שהשרת ידע מה סוג הקובץ.

### שדות, תכונות ופעולות ב-`ImageUploadService`

| רכיב (`Member`) | סוג (`Field / Method`) | תפקיד במחלקה |
| :--- | :--- | :--- |
| `_httpClient` | `Field` (`HttpClient`) | לקוח ה־HTTP לשליחת בקשות ההעלאה |
| `_jsonOptions` | `Field` (`JsonSerializerOptions`) | הגדרות `JsonSerializerDefaults.Web` לפענוח תשובת השרת |
| `PickImageFromDeviceAsync()` | `Method` (`Task<ImageSelection?>`) | פותח בורר תמונות (`PickPhotosAsync` עם `SelectionLimit = 1`) וקורא בתים |
| `LoadSampleImageAsync()` | `Method` (`Task<ImageSelection>`) | טוען תמונת דוגמה מהחבילה (או PNG גיבוי) לבדיקה מהירה |
| `UploadImageAsync(image, description)` | `Method` (`Task<ImageUploadResult>`) | אורז `StreamContent` + `StringContent` ב־`MultipartFormDataContent` ושולח `POST` |

### השינוי הקטן בקוד

```csharp
public async Task<ImageUploadResult> UploadImageAsync(ImageSelection image, string description)
{
    using MultipartFormDataContent form = new MultipartFormDataContent();

    using MemoryStream imageStream = new MemoryStream(image.Bytes);
    using StreamContent fileContent = new StreamContent(imageStream);
    fileContent.Headers.ContentType = new MediaTypeHeaderValue(image.ContentType);

    form.Add(fileContent, "file", image.FileName);

    using StringContent descriptionContent = new StringContent(description.Trim(), Encoding.UTF8);
    form.Add(descriptionContent, "description");

    HttpResponseMessage response = await _httpClient.PostAsync(APIConfig.ImageUploadUrl, form);
    string rawJson = await response.Content.ReadAsStringAsync();

    if (!response.IsSuccessStatusCode)
    {
        return new ImageUploadResult(false, (int)response.StatusCode, null, rawJson, $"העלאת התמונה נכשלה (HTTP {(int)response.StatusCode}).");
    }

    ImageUploadResponse? parsed = JsonSerializer.Deserialize<ImageUploadResponse>(rawJson, _jsonOptions);
    return new ImageUploadResult(true, (int)response.StatusCode, parsed, rawJson, string.Empty);
}
```

---

## 6. פירוק `ImageUploadViewModel`

### מושגים חדשים והסבר לפני הקוד
ה־ViewModel אינו משתמש ישירות ב־`MediaPicker` או ב־`HttpClient` — הוא קורא ל־`IImageUploadService`, הופך את מערך הבתים ל־`ImageSource.FromStream(...)` עבור פקד ה־`Image` ב־XAML, ושולט בזמינות כפתור השליחה באמצעות `CanUploadImage()`.

### שדות, תכונות ופעולות ב-`ImageUploadViewModel`

| רכיב (`Member`) | סוג (`Property / Command`) | תפקיד במחלקה |
| :--- | :--- | :--- |
| `PreviewImage` / `HasImage` | `Property` (`ImageSource?` / `bool`) | תצוגה מקדימה של התמונה שנבחרה |
| `FileName` / `FileSizeText` | `Property` (`string`) | שם הקובץ וגודלו ב־KB |
| `Description` | `Property` (`string`) | תיאור טקסטואלי שנשלח יחד עם התמונה |
| `PickImageCommand` | `ICommand` | מפעיל בחירת תמונה מהמכשיר |
| `LoadSampleImageCommand` | `ICommand` | טוען תמונת דוגמה מוכנה לשליחה |
| `UploadImageCommand` | `ICommand` | שולח את התמונה לשרת רק כשנבחרה תמונה ויש תיאור |

---

## אימות ובדיקות לשלב 7

- `dotnet build` עובר עם **0 אזהרות ו־0 שגיאות** (משתמש ב־`PickPhotosAsync` העדכני של .NET 10 MAUI).
- ב־`LearnWebAPI.Tests/ImageUploadTests.cs` מאומתים: בניית `multipart/form-data` עם שם קובץ ותיאור, תנאי `CanExecute` לפני ואחרי בחירת תמונה, וטיפול בשגיאת שרת `500`.
- **נקודת ביקורת לתלמיד:** מדוע שלחנו את התמונה באמצעות `MultipartFormDataContent` ולא כמחרוזת רגילה ב־`application/json`, ומה תפקידו של `ContentType` (`image/png` / `image/jpeg`) ב־`StreamContent`?
