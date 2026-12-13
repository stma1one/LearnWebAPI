# שלב 1 (ענף `main`): יסודות WebAPI, ארכיטקטורת REST ותשתית MVVM

> **סרטון מלווה (אופציונלי לגיבוי):** [WebAPI - פרק 01: איך האפליקציה יודעת?](https://youtu.be/VlR5U7ombdw)  
> **תיעוד השירות:** [תיעוד JSONMockAPI](https://jsonmockapi.com/docs/)  
> **ענף Git:** `main` — מכיל `Models`, `ViewModels` ו־`Views` בלבד (**ללא** `Services` וללא תקשורת רשת עדיין).

---

## המטרה והזרימה

- **מה המשתמש מקבל:** אפליקציית .NET MAUI עובדת ומעוצבת ב־RTL המציגה מוצר פעיל (`ProductName` ו־`PriceText`), רשימת מוצרים בזיכרון המקומי (`Products`), וטופס להוספת מוצר מקומי — כך שמבינים את הפרדת השכבות ב־MVVM לפני שכותבים שורה אחת של רשת.
- **הזרימה צעד אחר צעד:**
  1. המשתמש מזין מזהה מוצר (`ProductId`) ולוחץ על **"טען מוצר מקומי"**, או בוחר מוצר מתוך `CollectionView`.
  2. `ProductViewModel` מאתר את האובייקט `Product` בזיכרון המקומי, מעדכן את `ProductName`, `Price`, `Currency` ו־`PriceText`, ומודיע למסך באמצעות `INotifyPropertyChanged`.
  3. המשתמש ממלא שם, מחיר ומטבע בטופס; תנאי `CanExecute` של `AddLocalProductCommand` מאפשר לחיצה רק כאשר הקלט תקין.
- **מה בונים בקוד:** `Models/Product.cs`, `ViewModels/BaseViewModel.cs`, `ViewModels/ProductViewModel.cs`, `Views/ProductPage.xaml`, רישום DI ב־`MauiProgram.cs`, ובדיקות `ProductViewModelTests.cs`.

---

## 1. איך אפליקציה מדברת עם העולם? (הסבר מלא מאפס)

כאשר לוחצים על כפתור באפליקציה וכעבור רגע מופיעים על המסך שם מוצר ומחיר — המידע הזה בדרך כלל **אינו שמור בטלפון**. הוא מגיע משירות ברשת:

- **Client (לקוח):** האפליקציה שלנו בטלפון, שיוזמת ושולחת בקשות לקבלת מידע או לביצוע פעולה.
- **Server (שרת):** מחשב מרוחק שמקבל את הבקשה, בודק הרשאות, מבצע חישוב או פונה למסד נתונים, ומחזיר תשובה.
- **Web Service (שירות רשת):** שירות תוכנה שניתן לפנות אליו דרך האינטרנט באמצעות ממשק מוסכם. אותו שירות יכול לשרת אפליקציות שונות שנכתבו בשפות שונות.
- **API (Application Programming Interface):** החוזה שמגדיר מה מותר לבקש, איך שולחים את הבקשה ומה צפוי לחזור. כשממשק כזה זמין דרך הרשת הוא נקרא **Web API**.
- **REST:** סגנון תכנון לממשקי Web API המארגן מידע סביב **משאבים** (Resources) כמו `products` או `users`.

| שיטת HTTP | מטרת הפעולה | דוגמת כתובת מול `fake.jsonmockapi.com` |
| :--- | :--- | :--- |
| **`GET`** | קריאת מידע מהשרת | `GET /products/1` או `GET /products?length=10` |
| **`POST`** | יצירת משאב חדש | `POST /products` או `POST /users` |
| **`PUT`** | עדכון משאב קיים (שליחת האובייקט המלא) | `PUT /products/1` |
| **`DELETE`** | מחיקת משאב | `DELETE /products/1` |

> **חשוב לדעת:** עמוד התיעוד נמצא בכתובת `jsonmockapi.com/docs`, אך האפליקציה פונה לכתובת השירות עצמו: `https://fake.jsonmockapi.com`. זהו שירות לתרגול — פעולות שינוי (`POST`, `PUT`, `DELETE`) מדמות הצלחה אך אינן שומרות נתונים באופן קבוע.

---

## 2. תרשים זרימה וחלוקת אחריות בשלב 1

```mermaid
sequenceDiagram
    actor User as משתמש
    participant View as ProductPage (View / XAML)
    participant VM as ProductViewModel (ViewModel)
    participant Model as Product (Model)

    User->>View: מקליד ProductId ולוחץ "טען מוצר מקומי"
    View->>VM: מפעיל LoadSampleProductCommand
    VM->>Model: קורא אובייקט Product מהאוסף המקומי
    Model-->>VM: Id, ProductName, Price, Currency
    VM-->>View: מעדכן ProductName ו-PriceText דרך PropertyChanged
    View-->>User: מציג את המוצר המעודכן על המסך
```

---

## 3. צילום מסך חי של שלב 1 (MAUI DevFlow)

![צילום מסך חי של ProductPage בשלב 1](../Images/Stage-01-MVVM-Foundation-live.png)

---

## 4. פירוק המודל `Product`

### מושגים חדשים והסבר לפני הקוד
אובייקט C# חי בזיכרון של האפליקציה. כדי שבשלבים הבאים נוכל להעביר אותו מול השרת כ־JSON, אנו מוסיפים כבר כאן על כל מאפיין את התגית `[JsonPropertyName("...")]` מתוך `System.Text.Json.Serialization`. תגית זו קובעת במפורש את שם השדה ב־JSON עבור כל מאפיין ב־C#. את המחיר מגדירים בטיפוס `decimal` (ולא `double`) לשמירה על דיוק כספי.

### איפה הקוד שייך ולמה
`LearnWEBAPI/Models/Product.cs` — שכבת ה־`Model` מייצגת את מבנה הנתונים הטהור של מוצר ללא לוגיקה עסקית וללא תצוגה.

### שדות, תכונות ופעולות ב-`Product`

| רכיב (`Member`) | סוג (`Property`) | תפקיד במחלקה |
| :--- | :--- | :--- |
| `Id` | `int` | מזהה ייחודי של המוצר (`[JsonPropertyName("id")]`) |
| `ProductName` | `string` | שם המוצר (`[JsonPropertyName("productName")]`) |
| `Price` | `decimal` | מחיר המוצר בדיוק עשרוני (`[JsonPropertyName("price")]`) |
| `Currency` | `string` | קוד המטבע, למשל `"USD"` (`[JsonPropertyName("currency")]`) |

### השינוי הקטן בקוד

```csharp
using System.Text.Json.Serialization;

namespace LearnWebAPI.Models;

public class Product
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("productName")]
    public string ProductName { get; set; } = string.Empty;

    [JsonPropertyName("price")]
    public decimal Price { get; set; }

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = "USD";
}
```

---

## 5. פירוק `BaseViewModel`

### מושגים חדשים והסבר לפני הקוד
ב־MVVM, המסך (`View`) לא יודע להתעדכן לבד כשמשתנה ערך ב־C#. לשם כך מממשים את הממשק `INotifyPropertyChanged` ומפעילים את האירוע `PropertyChanged` בתוך כל setter (3 שורות מפורשות: בדיקה שהערך השתנה, שמירה בשדה, והפעלת `OnPropertyChanged()`).

### איפה הקוד שייך ולמה
`LearnWEBAPI/ViewModels/BaseViewModel.cs` — מחלקת אב המשותפת לכל ה־ViewModels כדי שלא נשכפל מימוש `INotifyPropertyChanged` ומצבי טעינה/שגיאה.

### שדות, תכונות ופעולות ב-`BaseViewModel`

| רכיב (`Member`) | סוג (`Field / Property / Method`) | תפקיד במחלקה |
| :--- | :--- | :--- |
| `_isLoading`, `_errorMessage`, `_statusMessage` | `Field` (`private`) | שדות גיבוי פרטיים השומרים את מצב הטעינה וההודעות |
| `PropertyChanged` | `event PropertyChangedEventHandler?` | אירוע המודיע ל־XAML שמאפיין התעדכן |
| `IsLoading` / `IsNotLoading` | `Property` (`bool`) | מציין אם מתבצעת פעולה ברקע (לחיבור ל־`ActivityIndicator`) |
| `ErrorMessage` / `HasError` | `Property` (`string` / `bool`) | מחזיק הודעת שגיאה ידידותית ומתי להציגה |
| `StatusMessage` / `HasStatus` | `Property` (`string` / `bool`) | מחזיק הודעת הצלחה/סטטוס ומתי להציגה |
| `OnPropertyChanged(string?)` | `Method` (`protected`) | מפעיל את האירוע `PropertyChanged` עבור שם המאפיין שהשתנה |

### השינוי הקטן בקוד

```csharp
public class BaseViewModel : INotifyPropertyChanged
{
    private bool _isLoading;
    public event PropertyChangedEventHandler? PropertyChanged;

    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            if (_isLoading == value) return;
            _isLoading = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsNotLoading));
        }
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
```

---

## 6. פירוק `ProductViewModel`

### מושגים חדשים והסבר לפני הקוד
ה־ViewModel מחזיק את הנתונים שהמסך מציג ואת הפקודות (`ICommand`) שהכפתורים מפעילים. שימו לב לשני כללים חשובים: `PriceText` משלב את המחיר עם `Currency` מתוך הנתונים עצמם (ולא מניח שקלים), ו־`CanExecute` שולט בזמינות הכפתורים ישירות מתוך ה־ViewModel.

### איפה הקוד שייך ולמה
`LearnWEBAPI/ViewModels/ProductViewModel.cs` — שכבת ה־`ViewModel` מתווכת בין המסך לנתונים, ללא תלות בפקדי XAML.

### שדות, תכונות ופעולות ב-`ProductViewModel`

| רכיב (`Member`) | סוג (`Property / Command / Method`) | תפקיד במחלקה |
| :--- | :--- | :--- |
| `Products` | `ObservableCollection<Product>` | אוסף המוצרים המוצג ב־`CollectionView` ומתעדכן אוטומטית |
| `ProductId`, `ProductName`, `Price`, `Currency` | `Property` | שדות המוצר הפעיל המוצג בכרטיס הראשי |
| `PriceText` | `Property` (`string`) | תצוגת מחיר + מטבע מפורמטת (`"129.99 USD"`) |
| `NewProductName`, `NewPriceText`, `NewCurrency` | `Property` (`string`) | שדות הקלט של טופס הוספת המוצר המקומי |
| `ResponseText` | `Property` (`string`) | פלט טקסט המציג את תוצאת הפעולה |
| `LoadSampleProductCommand` | `ICommand` | טוען מוצר לפי `ProductId` מתוך `Products` |
| `AddLocalProductCommand` | `ICommand` | מוסיף מוצר חדש ל־`Products` רק כש־`CanAddLocalProduct()` מחזיר `true` |
| `SelectProductCommand` / `ClearFormCommand` | `ICommand` | בוחר מוצר מהרשימה או מנקה את הטופס |

### השינוי הקטן בקוד

```csharp
public string PriceText => $"{Price.ToString("0.00", CultureInfo.InvariantCulture)} {Currency}";

private void ExecuteLoadSampleProduct()
{
    ErrorMessage = string.Empty;
    Product? product = Products.FirstOrDefault(p => p.Id == ProductId);
    if (product == null)
    {
        ErrorMessage = $"לא נמצא מוצר מקומי עם מזהה {ProductId}.";
        return;
    }

    ApplyProductToDisplay(product);
    StatusMessage = $"המוצר #{product.Id} נטען מהרשימה המקומית.";
}
```

---

## אימות ובדיקות לשלב 1

- `dotnet build` עובר עם 0 שגיאות ו־0 אזהרות.
- ב־`LearnWebAPI.Tests/ProductViewModelTests.cs` מאומתים: `PriceText`, טעינת מוצר קיים/חסר, `CanExecute` ו־`PropertyChanged`.
- **נקודת ביקורת לתלמיד:** מדוע הגדרנו `Price` כ־`decimal` ולא כ־`double`, ומדוע `ProductViewModel` אינו כולל עדיין `HttpClient` בשלב זה?
