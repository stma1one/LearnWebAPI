# תרשימי ארכיטקטורה ופרומפטים לתיק הפרויקט (883589)

קובץ זה נוצר אוטומטית מתוך קוד הפרויקט על ידי `Generate-Architecture-Diagrams.py`.
הוא מכיל את **תרשים זרימת המסכים (Screen Flow Diagram)** ואת **תרשים המחלקות (UML Class Diagram)** — כולל **תמונות PNG ויזואליות מוכנות** (`Learning/Images/Screen-Flow.png` ו-`Learning/Images/Architecture-UML.png`) — לשילוב בפרק **"מבנה / ארכיטקטורה של הפרויקט"** בתיק הפרויקט ובספר הלמידה (`MAUI-Learning-Book.pdf`).

---

## 1. תרשים זרימת מסכים (Screen Flow Diagram)

![תרשים זרימת מסכים (Screen Flow)](../Images/Screen-Flow.png)

```mermaid
flowchart TD
  AppShell(["AppShell (נקודת פתיחה וניווט)"])
  AppShell -->|"Shell Tab / Flyout"| ProductPage
  AppShell -->|"Shell Tab / Flyout"| LoginPage
  AppShell -->|"Shell Tab / Flyout"| RegisterPage
  AppShell -->|"Shell Tab / Flyout"| ImageUploadPage
```

### פרומפט שמור ליצירת תרשים זרימת המסכים בעיצוב גרפי:
> צור תרשים זרימת מסכים (Screen Flow Diagram) נקי וברור עבור אפליקציית .NET MAUI. מסך הפתיחה וההיררכיה הראשיים מנוהלים ב-`AppShell`, והמסכים בפרויקט הם: `ImageUploadPage, LoginPage, ProductPage, RegisterPage`. הצג חיצים ברורים למעברי הניווט (`Shell.Current.GoToAsync`) בין המסכים לפי מבנה ה-Mermaid שלעיל.

---

## 2. תרשים מחלקות (UML Class Diagram)

![תרשים מחלקות (UML Class Diagram)](../Images/Architecture-UML.png)

```mermaid
classDiagram
  direction TB
  class AppShell {
  }
  class AuthUser {
    +int Id
    +string Name
    +string Email
  }
  class ImageUploadResponse {
    +string Url
    +string Origin
    +ImageSelection() record
    +ImageUploadResult() record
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
  class APIConfig {
  }
  class AuthApiService {
    +string? CurrentToken
    +LoginAsync() Task~AuthLoginResult~
    +SimpleLoginAsync() Task~AuthLoginResult~
    +RegisterAsync() Task~AuthRegisterResult~
    +GetStoredTokenAsync() Task~string?~
    +Logout() void
  }
  class DialogService {
    +ConfirmAsync() Task~bool~
  }
  class IAuthApiService {
    <<interface>>
    +AuthLoginResult() record
    +AuthRegisterResult() record
  }
  class IDialogService {
    <<interface>>
  }
  class IImageUploadService {
    <<interface>>
  }
  class ImageUploadService {
    +PickImageFromDeviceAsync() Task~ImageSelection?~
    +LoadSampleImageAsync() Task~ImageSelection~
    +UploadImageAsync() Task~ImageUploadResult~
  }
  class IProductApiService {
    <<interface>>
  }
  class ITokenStorageService {
    <<interface>>
  }
  class ProductApiService {
    +GetProductAsync() Task~Product?~
    +GetProductsAsync() Task~List~Product~~
    +CreateProductAsync() Task~string~
    +UpdateProductAsync() Task~string~
    +DeleteProductAsync() Task~string~
    +ParseProductResponse() ProductResponse?
  }
  class SecureTokenStorageService {
    +SaveTokenAsync() Task
    +GetTokenAsync() Task~string?~
    +ClearToken() void
  }
  class BaseViewModel {
  }
  class ImageUploadViewModel {
    +PickImageAsync() Task
    +LoadSampleImageAsync() Task
    +UploadImageAsync() Task
  }
  class LoginViewModel {
    +LoginAsync() Task
    +SimpleLoginAsync() Task
  }
  class ProductViewModel {
    +ObservableCollection~Product~ Products
    +LoadProductFromApiAsync() Task
    +LoadProductsListAsync() Task
    +CreateProductAsync() Task
    +UpdateProductAsync() Task
    +DeleteProductAsync() Task
  }
  class RegisterViewModel {
    +RegisterAsync() Task
  }
  class ImageUploadPage {
  }
  class LoginPage {
  }
  class ProductPage {
  }
  class RegisterPage {
  }
  IAuthApiService <|-- AuthApiService
  AuthApiService ..> ITokenStorageService : DI
  IDialogService <|-- DialogService
  IImageUploadService <|-- ImageUploadService
  IProductApiService <|-- ProductApiService
  ProductApiService ..> ITokenStorageService : DI
  ITokenStorageService <|-- SecureTokenStorageService
  INotifyPropertyChanged <|-- BaseViewModel
  BaseViewModel <|-- ImageUploadViewModel
  ImageUploadViewModel ..> IImageUploadService : DI
  BaseViewModel <|-- LoginViewModel
  LoginViewModel ..> IAuthApiService : DI
  BaseViewModel <|-- ProductViewModel
  ProductViewModel ..> IProductApiService : DI
  ProductViewModel ..> IDialogService : DI
  BaseViewModel <|-- RegisterViewModel
  RegisterViewModel ..> IAuthApiService : DI
  ContentPage <|-- ImageUploadPage
  ImageUploadPage ..> ImageUploadViewModel : DI
  ContentPage <|-- LoginPage
  LoginPage ..> LoginViewModel : DI
  ContentPage <|-- ProductPage
  ProductPage ..> ProductViewModel : DI
  ContentPage <|-- RegisterPage
  RegisterPage ..> RegisterViewModel : DI
```

### פרומפט שמור ליצירת תרשים ה-UML בעיצוב גרפי:
> צור תרשים מחלקות UML תקני (UML Class Diagram) המחולק לשכבות MVVM (`Models`, `Services`, `ViewModels`, `Views`) עבור פרויקט ה-.NET MAUI, כולל קשרי ירושה (`<|--`), הכלה, והזרקת תלויות בבנאי (`..> DI`), בהתבסס על הגדרת ה-Mermaid שלעיל.
