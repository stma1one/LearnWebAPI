# שלב 1 (ענף `main`): תשתית MVVM והכרת עולם ה-WebAPI

> **סרטון מלווה:** [WebAPI - פרק 01: איך האפליקציה יודעת?](https://youtu.be/VlR5U7ombdw)  
> **תיעוד ה-API של הסדרה:** [תיעוד JSONMockAPI](https://jsonmockapi.com/docs/)  
> **ענף Git:** `main` (כולל `Models`, `ViewModels`, `Views` בלבד — **ללא** תיקיית `Services` וללא תקשורת רשת עדיין).

---

## המטרה והזרימה

**מה המשתמש מקבל בשלב זה:**  
אפליקציית .NET MAUI עובדת ומעוצבת ב־RTL המציגה מוצר פעיל (`ProductName` ו־`PriceText`), רשימת מוצרים בזיכרון המקומי (`Products`), וטופס להוספת מוצר מקומי — כך שהתלמיד מבין היטב את הפרדת השכבות ב־MVVM עוד לפני שכותבים שורה אחת של `HttpClient`.

**זרימת העבודה בשלב 1:**
1. המשתמש מזין מזהה מוצר (`ProductId`) ולוחץ על כפתור הטעינה המקומית (`LoadSampleProductCommand`), או בוחר מוצר מתוך `CollectionView`.
2. ה־`ProductViewModel` מאתר את האובייקט `Product` בזיכרון, מעדכן את `ProductName`, `Price`, `Currency` ו־`PriceText`, ומודיע למסך באמצעות `INotifyPropertyChanged`.
3. המשתמש ממלא שם, מחיר ומטבע בטופס; תנאי `CanExecute` של `AddLocalProductCommand` מאפשר לחיצה רק כאשר הקלט תקין.
4. בפרקים הבאים נחליף בהדרגה את העבודה המקומית בהמרת JSON (שלב 2) ובשכבת `Services` המתחברת לשרת `https://fake.jsonmockapi.com` (שלבים 3–5).

**מה נבנה בקוד בשלב 1:**
- מודל נתונים: `Models/Product.cs` (4 שדות: `Id`, `ProductName`, `Price`, `Currency`).
- תשתית MVVM: `ViewModels/BaseViewModel.cs` ו־`ViewModels/ProductViewModel.cs`.
- מסך תצוגה: `Views/ProductPage.xaml` ו־`Views/ProductPage.xaml.cs`.
- רישום ב־DI: `MauiProgram.cs` (`RegisterViewModels` ו־`RegisterViews`).
- בדיקות יחידה: `LearnWebAPI.Tests/ProductViewModelTests.cs`.

---

## מושגי יסוד מפרק 1: Client, Server, Web Service, API ו-REST

לפני שנכתוב קוד, חשוב להכיר את השפה המשותפת שבה האפליקציה שלנו תדבר עם העולם:

| מושג | תפקידו במערכת | דוגמה מהסדרה |
| :--- | :--- | :--- |
| **Client (לקוח)** | האפליקציה שמבקשת מידע או פעולה | אפליקציית ה-.NET MAUI שלנו |
| **Server (שרת)** | המערכת שמקבלת את הבקשה ומחזירה תשובה | השירות `fake.jsonmockapi.com` |
| **Web Service / Web API** | ממשק מוסכם הזמין דרך הרשת (חוזה) | נתיבי המוצרים `products/1`, `products?length=10` |
| **REST** | סגנון תכנון סביב משאבים ופעולות HTTP | `GET` (קריאה), `POST` (יצירה), `PUT` (עדכון), `DELETE` (מחיקה) |

> **חשוב לדעת על השירות לתרגול:** השירות `fake.jsonmockapi.com` מאפשר לתרגל בקשות אמיתיות בלי לבנות שרת משלנו, אך פעולות השינוי (`POST`, `PUT`, `DELETE`) מדמות הצלחה ואינן שומרות את הנתונים באופן קבוע.

---

## צילום מסך חי של שלב 1 (באמצעות MAUI DevFlow)

*(צילום מסך אמיתי מהאפליקציה הפועלת בשלב 1)*

![צילום מסך חי של ProductPage בשלב 1](../Images/Stage-01-MVVM-Foundation-live.png)

---

## צעד 1: הגדרת המודל `Product`

**הסבר לפני קוד:**  
מחלקת המודל (`Models/Product.cs`) מגדירה את מבנה הנתונים של מוצר בודד בזיכרון של C#. בתשובה האמיתית של `jsonmockapi.com` קיימים שדות נוספים (כגון תיאור, קטגוריה ותמונות), אך בהתאם לסרטונים נגדיר ארבעה מאפיינים מדויקים בלבד: `Id` (מספר שלם), `ProductName` (מחרוזת), `Price` (`decimal` לדיוק כספי) ו־`Currency` (מחרוזת).

**קובץ:** `LearnWEBAPI/Models/Product.cs`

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

> **למה הוספנו `[JsonPropertyName("...")]`?** תגיות אלה (מתוך `System.Text.Json.Serialization`) מגדירות במפורש את שם השדה המדויק ב־JSON עבור כל מאפיין ב־C#, ומונעות טעויות מיפוי בעת מעבר ל־WebAPI.

---

## צעד 2: מימוש `BaseViewModel` עם `INotifyPropertyChanged`

**הסבר לפני קוד:**  
ב־MVVM, המסך (`View`) לא מתעדכן אוטומטית כאשר משתנה רגיל ב־C# משנה ערך. כדי ש־MAUI ידע לרענן את ה־`Label` או ה־`ActivityIndicator`, ה־`ViewModel` מממש את הממשק `INotifyPropertyChanged` ומפעיל את האירוע `PropertyChanged` בכל שינוי. אנחנו כותבים זאת בצורה מפורשת וברורה (3 שורות בכל setter) כדי להבין בדיוק מה מתרחש מאחורי הקלעים.

**קובץ:** `LearnWEBAPI/ViewModels/BaseViewModel.cs`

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

## צעד 3: בניית `ProductViewModel` (מצב מקומי ללא שרת)

**הסבר לפני קוד:**  
`ProductViewModel` מחזיק את הנתונים שהמסך מציג (`ProductName`, `PriceText`, `Products`, `ResponseText`) ואת הפקודות (`ICommand`). שימו לב לשני עקרונות חשובים:
1. **`PriceText`** מחבר את המחיר עם `Currency` מתוך הנתונים עצמם — איננו מניחים שהמחיר הוא בשקלים.
2. **`CanExecute`** בפקודות `LoadSampleProductCommand` ו־`AddLocalProductCommand` שולט בזמינות הכפתורים ישירות מה־ViewModel, בלי לקשור `IsEnabled` ידנית ב־XAML.

**קובץ:** `LearnWEBAPI/ViewModels/ProductViewModel.cs` (מקטע מרכזי)

```csharp
public string PriceText => $"{Price.ToString("0.00", CultureInfo.InvariantCulture)} {Currency}";

private bool CanAddLocalProduct()
{
    if (IsLoading) return false;
    if (string.IsNullOrWhiteSpace(NewProductName)) return false;
    if (string.IsNullOrWhiteSpace(NewCurrency)) return false;
    return decimal.TryParse(NewPriceText, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsedPrice)
           && parsedPrice > 0;
}
```

---

## צעד 4: חיבור המסך `ProductPage.xaml` ורישום DI

**הסבר לפני קוד:**  
ה־XAML משתמש ב־Compiled Bindings (`x:DataType="vm:ProductViewModel"`) לביצועים טובים יותר ולבדיקת שגיאות כבר בזמן הידור. שני ה־`Label` המרכזיים קשורים ל־`ProductName` ול־`PriceText`, בדיוק כפי שמוצג בסרטון. ברישום ה־DI ב־`MauiProgram.cs` אנו מפרידים למתודות הרחבה נקיות: `RegisterViewModels()` ו־`RegisterViews()`.

**קובץ:** `LearnWEBAPI/Views/ProductPage.xaml` (מקטע ה־Binding המרכזי)

```xml
<Label AutomationId="ProductNameLabel"
       Text="{Binding ProductName}"
       FontSize="18"
       FontAttributes="Bold" />

<Label AutomationId="PriceTextLabel"
       Text="{Binding PriceText}"
       FontSize="16"
       FontAttributes="Bold"
       TextColor="{StaticResource Primary}" />
```

---

## אימות ובדיקות לשלב 1

- **בנייה:** `dotnet build` עובר בהצלחה ללא שגיאות.
- **בדיקות יחידה (`xunit.v3`):** ב־`LearnWebAPI.Tests/ProductViewModelTests.cs` נבדקים עיצוב `PriceText`, טעינת מוצר קיים/חסר, תקינות `CanExecute`, ואירוע `PropertyChanged`.
- **נקודת ביקורת לתלמיד:** מדוע הגדרנו את `Price` מטיפוס `decimal` ולא `double`, ומדוע `ProductViewModel` אינו כולל עדיין `HttpClient` בשלב זה?
