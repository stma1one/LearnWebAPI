# LearnWebAPI — לימוד Web API ב-.NET MAUI צעד אחר צעד

מאגר לימודי זה מדגים בנייה מדורגת של אפליקציית **.NET 10 MAUI** בארכיטקטורת **Vanilla C# MVVM**, המתחברת לשירותי **REST / Web API** — מהבסיס המקומי ועד ל־CRUD מלא, הזדהות עם JWT, יצירת חשבון והעלאת תמונות.

המאגר מלווה ומגבה את סדרת הסרטונים **"WebAPI — מהטלפון לשרת ובחזרה"** (מבוסס על [תיעוד JSONMockAPI](https://jsonmockapi.com/docs/)).

---

## סדרת הסרטונים ב-YouTube

| פרק | נושא הסרטון | קישור |
| :--- | :--- | :--- |
| **פרק 01** | איך האפליקציה יודעת? (Client, Server, API, REST) | [לצפייה בפרק 01](https://youtu.be/VlR5U7ombdw) |
| **פרק 02** | מהו JSON? (Serialize ו-Deserialize) | [לצפייה בפרק 02](https://youtu.be/yut5P8Uh8HM) |
| **פרק 03** | מהשרת למסך (`HTTP GET`, `HttpClient` ו-DI) | [לצפייה בפרק 03](https://youtu.be/qiL5FlEBMN8) |
| **פרק 04** | מהאפליקציה לשרת (`HTTP POST`, `StringContent` ושגיאות) | [לצפייה בפרק 04](https://youtu.be/0ilheFP89Ng) |
| **פרק 05** | פעולות עדכון ומחיקה (`HTTP PUT` ו-`HTTP DELETE`) | [לצפייה בפרק 05](https://youtu.be/1epzfzE5fwQ) |

---

## שלבי הפרויקט (Git Branches)

כל שלב נמצא ב־Branch ייעודי משלו כדי שתוכלו לעבור בין השלבים ולראות בדיוק מה נוסף בכל פרק:

| שלב | ענף (`Branch`) | מה נבנה בשלב זה |
| :--- | :--- | :--- |
| **שלב 1** | `main` | תשתית MVVM נקייה: `Models` (עם `[JsonPropertyName]`), `ViewModels`, `Views` — **ללא** תיקיית `Services` וללא תקשורת רשת. כולל את כל מדריכי הקורס וה־PDFים. |
| **שלב 2** | `stage-02-json-serialization` | הפרדת תחומי אחריות (Separation of Concerns): `IProductApiService` + `MockProductApiService` המדמה עבודה מול שרת וממיר `Product` ↔ `JSON` ללא `HttpClient`. |
| **שלב 3** | `stage-03-http-get` | חיבור אמיתי ל־WebAPI: `APIConfig`, `ProductApiService`, `HttpClient`, בקשות `HTTP GET` ורישום Singleton ב־DI (`MauiProgram.cs`). |
| **שלב 4** | `stage-04-http-post` | שליחת נתונים לשרת (`HTTP POST` עם `StringContent`), מחלקת התגובה `ProductResponse`, תצוגת `ResponseText` וטיפול בשגיאות (`401`, `404`, `500`). |
| **שלב 5** | `stage-05-http-put-delete` | השלמת CRUD: עדכון מוצר (`PUT`), מחיקה (`DELETE` ללא גוף בקשה), שירות אישור `DialogService` (`DisplayAlertAsync`) ועדכון הרשימה רק לאחר הצלחת השרת. |
| **שלב 6** | `stage-06-auth-login` | תהליכי הזדהות והרשמה: `LoginPage` (התחברות עם **JWT Token** + התחברות פשוטה), `RegisterPage` (`POST /users`), פירוק JWT, מיפוי `expires_in` ושמירת Token ב־`SecureStorage`. |
| **שלב 7** | `stage-07-image-upload` | העלאת תמונה לשרת (`ImageUploadPage` + `ImageUploadService`): בחירת תמונה (`MediaPicker.PickPhotosAsync`) ושליחת קובץ בינארי ב־`MultipartFormDataContent` + `StreamContent`. |

---

## מסמכי הדרכה, תרשימי זרימה וספר הלמידה (PDF ו-Markdown)

- **קבצי ה-PDF המלאים** נמצאים בתוך תיקיית פרויקט ה-MAUI: **`LearnWEBAPI/docs/`**
  - `LearnWEBAPI/docs/MAUI-Learning-Book.pdf` — ספר הלמידה המלא והמאוחד
  - `LearnWEBAPI/docs/Architecture-And-UML.pdf` — תרשימי ארכיטקטורה, Screen Flow ו-UML Class Diagram
  - `LearnWEBAPI/docs/Stage-01-MVVM-Foundation-Guide.pdf` .. `Stage-07-Image-Upload-Guide.pdf` — מדריכים עצמאיים צעד-אחר-צעד לכל שלב (כולל תרשימי `Sequence Diagram`, פירוק מלא של כל מחלקה וצילומי מסך חיים)
  - `LearnWEBAPI/docs/Test-Documentation.pdf` — תיעוד כל בדיקות היחידה (`xunit.v3`)
- **מקורות ה-Markdown והצילומים** נמצאים בתיקיית **`Learning/`** (`Learning/Guides/`, `Learning/Images/`, `Learning/Diagrams/`).

---

## איך עוברים בין השלבים ומריצים מקומית

### מעבר בין שלבים ב-Git
```powershell
git checkout stage-02-json-serialization
# או לכל שלב אחר, לדוגמה:
git checkout stage-06-auth-login
```

### בנייה והרצת בדיקות היחידה (`xunit.v3`)
```powershell
dotnet build LearnWEBAPI\LearnWebAPI.csproj -f net10.0
dotnet run --project LearnWebAPI.Tests\LearnWebAPI.Tests.csproj
```

---

## קרדיט ורישיון

- פותח לצורכי הוראה ולמידה של פיתוח אפליקציות .NET MAUI ו-Web API (טל סימון, 2026).
- כתובת שירות התרגול: [`https://fake.jsonmockapi.com`](https://jsonmockapi.com/docs/) (שירות תרגול — פעולות שינוי מדמות תשובה ואינן נשמרות קבוע).
