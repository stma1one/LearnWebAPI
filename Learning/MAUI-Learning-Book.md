# ספר הלמידה — LearnWebAPI (.NET MAUI)

ספר למידה עצמאי ומלא המלווה ומגבה את סדרת הסרטונים **"WebAPI — מהטלפון לשרת ובחזרה"** (מבוסס על [תיעוד JSONMockAPI](https://jsonmockapi.com/docs/)). הספר מסביר כל מושג מאפס, מציג תרשימי זרימה וחלוקת אחריות בין `View` ↔ `ViewModel` ↔ `Service` ↔ `WebAPI`, וכולל צילומי מסך חיים מאפליקציה פועלת באמצעות MAUI DevFlow.

---

## מפת דרכים ושלבי הפרויקט (Git Branches)

| שלב | ענף Git | מקור / סרטון | תכולת הקוד בשלב |
| :--- | :--- | :--- | :--- |
| **שלב 1** | `main` | [פרק 01: איך האפליקציה יודעת?](https://youtu.be/VlR5U7ombdw) | `Models` (`[JsonPropertyName]`), `ViewModels`, `Views` בלבד — ללא `Services` + כל המסמכים ב־`LearnWEBAPI/docs/` |
| **שלב 2** | `stage-02-json-serialization` | [פרק 02: מהו JSON?](https://youtu.be/yut5P8Uh8HM) | `IProductApiService` + `MockProductApiService` (Separation of Concerns — סריאליזציה והדמיה ללא `HttpClient`) |
| **שלב 3** | `stage-03-http-get` | [פרק 03: מהשרת למסך](https://youtu.be/qiL5FlEBMN8) | `Services/APIConfig`, `ProductApiService`, `HttpClient`, `GET` ו־Singleton DI |
| **שלב 4** | `stage-04-http-post` | [פרק 04: מהאפליקציה לשרת](https://youtu.be/0ilheFP89Ng) | `POST`, `StringContent`, `ProductResponse` (`[JsonPropertyName]`), `ResponseText` ושגיאות `401`/`404`/`500` |
| **שלב 5** | `stage-05-http-put-delete` | [פרק 05: פעולות עדכון ומחיקה](https://youtu.be/1epzfzE5fwQ) | `PUT`, `DELETE`, אישור מחיקה (`DisplayAlertAsync` דרך `IDialogService`) ועדכון רשימה מאובטח |
| **שלב 6** | `stage-06-auth-login` | [Auth & Users API](https://jsonmockapi.com/docs/) | `LoginPage` (JWT + התחברות פשוטה), `RegisterPage` (`POST /users`), פירוק JWT ושמירת Token ב־`SecureStorage` |
| **שלב 7** | `stage-07-image-upload` | העלאת מדיה וקבצים | `ImageUploadPage`, `ImageUploadService` (`MultipartFormDataContent` + `StreamContent`), `MediaPicker.PickPhotosAsync` |

---

## ארכיטקטורה מלאה ותרשימי UML (כל 6 השלבים)

```mermaid
flowchart LR
    VP["Views / ProductPage"] <-->|Binding & ICommand| VMP["ViewModels / ProductViewModel"]
    VL["Views / LoginPage"] <-->|Binding & ICommand| VML["ViewModels / LoginViewModel"]
    VR["Views / RegisterPage"] <-->|Binding & ICommand| VMR["ViewModels / RegisterViewModel"]
    VMP -->|DI: IProductApiService| SP["Services / ProductApiService"]
    VMP -->|DI: IDialogService| SD["Services / DialogService"]
    VML -->|DI: IAuthApiService| SA["Services / AuthApiService"]
    VMR -->|DI: IAuthApiService| SA
    SP -->|BaseUrl| C["Services / APIConfig"]
    SA -->|BaseUrl| C
    SP -->|GET / POST / PUT / DELETE| API["fake.jsonmockapi.com"]
    SA -->|POST auth/login & POST users| API
```

```mermaid
classDiagram
    class Product {
        +int Id
        +string ProductName
        +decimal Price
        +string Currency
    }
    class LoginRequest {
        +string Email
        +string Password
    }
    class LoginResponse {
        +string Status
        +string Token
        +int ExpiresIn
        +AuthUser? User
    }
    class RegisterRequest {
        +string Name
        +string Email
        +string Password
    }
    class RegisterResponse {
        +int Id
        +string Name
        +string Email
        +string Username
    }
    class IProductApiService {
        <<interface>>
        +GetProductAsync(int) Task~Product?~
        +CreateProductAsync(Product) Task~string~
        +UpdateProductAsync(int, Product) Task~string~
        +DeleteProductAsync(int) Task~string~
    }
    class IAuthApiService {
        <<interface>>
        +string? CurrentToken
        +LoginAsync(string, string) Task~AuthLoginResult~
        +SimpleLoginAsync(string, string) Task~AuthLoginResult~
        +RegisterAsync(RegisterRequest) Task~AuthRegisterResult~
        +Logout() void
    }
    ProductViewModel --> IProductApiService
    LoginViewModel --> IAuthApiService
    RegisterViewModel --> IAuthApiService
    IAuthApiService --> LoginRequest
    IAuthApiService --> LoginResponse
    IAuthApiService --> RegisterRequest
    IAuthApiService --> RegisterResponse
```

---

## אינדקס מדריכי השלבים (כל 6 השלבים)

1. [שלב 1 — יסודות WebAPI, ארכיטקטורת REST, `[JsonPropertyName]` ותשתית MVVM](Guides/Stage-01-MVVM-Foundation-Guide.md)
2. [שלב 2 — מהו JSON? — `MockProductApiService` ו-Separation of Concerns](Guides/Stage-02-JSON-Serialization-Guide.md)
3. [שלב 3 — מהשרת למסך (`HttpClient`, `ProductApiService` ו-Singleton DI)](Guides/Stage-03-HTTP-GET-Guide.md)
4. [שלב 4 — מהאפליקציה לשרת (`HTTP POST`, `StringContent`, `ProductResponse` ושגיאות)](Guides/Stage-04-HTTP-POST-Guide.md)
5. [שלב 5 — פעולות עדכון ומחיקה (`HTTP PUT`, `DELETE` ו-`DisplayAlertAsync`)](Guides/Stage-05-HTTP-PUT-DELETE-Guide.md)
6. [שלב 6 — התחברות (`Login`), יצירת חשבון (`Register`), פירוק `JWT` ושמירת `Token`](Guides/Stage-06-Auth-Login-Guide.md)
7. [שלב 7 — שליחת תמונה לשרת (`MultipartFormDataContent`, `StreamContent` ו-`MediaPicker`)](Guides/Stage-07-Image-Upload-Guide.md)
