# ספר הלמידה — LearnWebAPI (.NET MAUI)

ספר למידה זה מלווה את סדרת הסרטונים **"WebAPI — מהטלפון לשרת ובחזרה"** (מבוסס על [תיעוד JSONMockAPI](https://jsonmockapi.com/docs/)) ומדגים כיצד לבנות אפליקציית .NET MAUI מסודרת בארכיטקטורת MVVM המתקשרת עם Web API בשלבים מדורגים — ענף Git ייעודי לכל שלב, כולל צילומי מסך חיים מאפליקציה פועלת באמצעות MAUI DevFlow.

---

## מפת דרכים ושלבי הפרויקט (Git Branches)

| שלב | ענף Git | מקור / סרטון | תכולת הקוד בשלב |
| :--- | :--- | :--- | :--- |
| **שלב 1** | `main` | [פרק 01: איך האפליקציה יודעת?](https://youtu.be/VlR5U7ombdw) | `Models` (`[JsonPropertyName]`), `ViewModels`, `Views` בלבד — ללא `Services` + כל מסמכי הסדרה |
| **שלב 2** | `stage-02-json-serialization` | [פרק 02: מהו JSON?](https://youtu.be/yut5P8Uh8HM) | המרת `Product` ל־JSON ובחזרה (`JsonSerializer`, `[JsonPropertyName]`, `JsonSerializerDefaults.Web`) |
| **שלב 3** | `stage-03-http-get` | [פרק 03: מהשרת למסך](https://youtu.be/qiL5FlEBMN8) | `Services/APIConfig`, `ProductApiService`, `HttpClient`, `GET` ו־Singleton DI |
| **שלב 4** | `stage-04-http-post` | [פרק 04: מהאפליקציה לשרת](https://youtu.be/0ilheFP89Ng) | `POST`, `StringContent`, `ProductResponse` (`[JsonPropertyName]`), `ResponseText` ושגיאות |
| **שלב 5** | `stage-05-http-put-delete` | [פרק 05: פעולות עדכון ומחיקה](https://youtu.be/1epzfzE5fwQ) | `PUT`, `DELETE`, אישור מחיקה (`DisplayAlertAsync`) ועדכון רשימה מאובטח |
| **שלב 6** | `stage-06-auth-login` | [Auth API — JSONMockAPI](https://jsonmockapi.com/docs/) | התחברות (`POST auth/login`), `JWT Token`, מיפוי `expires_in` עם `[JsonPropertyName]` ו־`401` |

---

## ארכיטקטורה מלאה ותרשימי UML (כל 6 השלבים)

האפליקציה מיישמת הפרדת שכבות נקייה ב־Vanilla C# MVVM עם הזרקת תלויות (`Dependency Injection`) ב־`MauiProgram.cs`:

```mermaid
flowchart LR
    VP["Views / ProductPage"] <-->|Binding & ICommand| VMP["ViewModels / ProductViewModel"]
    VL["Views / LoginPage"] <-->|Binding & ICommand| VML["ViewModels / LoginViewModel"]
    VMP -->|DI: IProductApiService| SP["Services / ProductApiService"]
    VMP -->|DI: IDialogService| SD["Services / DialogService"]
    VML -->|DI: IAuthApiService| SA["Services / AuthApiService"]
    SP -->|BaseUrl| C["Services / APIConfig"]
    SA -->|BaseUrl| C
    SP -->|GET / POST / PUT / DELETE| API["fake.jsonmockapi.com"]
    SA -->|POST auth/login + JWT| API
```

```mermaid
classDiagram
    class Product {
        +int Id
        +string ProductName
        +decimal Price
        +string Currency
    }
    class ProductResponse {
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
    class AuthUser {
        +int Id
        +string Name
        +string Email
    }
    class IProductApiService {
        <<interface>>
        +GetProductAsync(int) Task~Product?~
        +GetProductsAsync(int) Task~List~Product~~
        +CreateProductAsync(Product) Task~string~
        +UpdateProductAsync(int, Product) Task~string~
        +DeleteProductAsync(int) Task~string~
    }
    class IAuthApiService {
        <<interface>>
        +string? CurrentToken
        +LoginAsync(string, string) Task~AuthLoginResult~
        +Logout() void
    }
    class ProductViewModel {
        +string ProductName
        +string PriceText
        +ICommand LoadProductFromApiCommand
        +ICommand CreateProductCommand
        +ICommand UpdateProductCommand
        +ICommand DeleteProductCommand
    }
    class LoginViewModel {
        +string Email
        +string Password
        +string JwtToken
        +bool IsLoggedIn
        +ICommand LoginCommand
        +ICommand LogoutCommand
    }

    LoginResponse --> AuthUser
    ProductViewModel --> IProductApiService
    LoginViewModel --> IAuthApiService
    IProductApiService --> Product
    IProductApiService --> ProductResponse
    IAuthApiService --> LoginRequest
    IAuthApiService --> LoginResponse
```

---

## אינדקס מדריכי השלבים (כל 6 השלבים)

1. [שלב 1 — תשתית MVVM, תגית `[JsonPropertyName]` והכרת עולם ה-WebAPI](Guides/Stage-01-MVVM-Foundation-Guide.md)
2. [שלב 2 — מהו JSON? (Serialize ו-Deserialize)](Guides/Stage-02-JSON-Serialization-Guide.md)
3. [שלב 3 — מהשרת למסך (HttpClient, ProductApiService ו-DI)](Guides/Stage-03-HTTP-GET-Guide.md)
4. [שלב 4 — מהאפליקציה לשרת (HTTP POST, StringContent ו-ProductResponse)](Guides/Stage-04-HTTP-POST-Guide.md)
5. [שלב 5 — פעולות עדכון ומחיקה (HTTP PUT, DELETE ו-DisplayAlertAsync)](Guides/Stage-05-HTTP-PUT-DELETE-Guide.md)
6. [שלב 6 — התחברות משתמש (HTTP POST auth/login, JWT Token ו-`[JsonPropertyName("expires_in")]`)](Guides/Stage-06-Auth-Login-Guide.md)
