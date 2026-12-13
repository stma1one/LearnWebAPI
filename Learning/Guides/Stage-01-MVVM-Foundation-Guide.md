# שלב 1 (ענף `main`): יסודות WebAPI, ארכיטקטורת REST ותשתית MVVM

> **סרטון מלווה (אופציונלי לגיבוי):** [WebAPI - פרק 01: איך האפליקציה יודעת?](https://youtu.be/VlR5U7ombdw)  
> **תיעוד השירות:** [תיעוד JSONMockAPI](https://jsonmockapi.com/docs/)  
> **ענף Git:** `main` — מכיל `Models`, `ViewModels` ו־`Views` בלבד (**ללא** `Services` וללא תקשורת רשת עדיין).

---

## המטרה והזרימה

**מה תלמדו ותבנו בשלב זה:**  
מדריך זה נכתב בצורה עצמאית ומלאה (אינו מניח צפייה מוקדמת בסרטונים). בשלב 1 נבין כיצד אפליקציות סמארטפון מתקשרות עם שרתים מרוחקים (Client, Server, Web Service, API, REST ושיטות HTTP), ונבנה את שלוש השכבות הבסיסיות של MVVM ב-.NET MAUI — `Models`, `ViewModels` ו־`Views` — כדי שתשתית המסך תהיה נקייה ומוכנה לחיבור השירותים בשלבים הבאים.

**זרימת העבודה בשלב 1 (לפני חיבור לשרת):**
1. המשתמש מזין מזהה מוצר (`ProductId`) ולוחץ על **"טען מוצר מקומי"**, או בוחר מוצר מתוך `CollectionView`.
2. ה־`ProductViewModel` מאתר את המוצר באוסף המקומי, מעדכן את `ProductName`, `Price`, `Currency` ו־`PriceText`, ומודיע למסך באמצעות `INotifyPropertyChanged`.
3. המשתמש ממלא טופס מוצר חדש; תנאי `CanExecute` של `AddLocalProductCommand` מאפשר הפעלה רק כאשר הקלט תקין.

---

## 1. איך אפליקציה מדברת עם העולם? (הסבר מלא מאפס)

כאשר לוחצים על כפתור באפליקציה וכעבור רגע מופיעים על המסך שם מוצר ומחיר — המידע הזה בדרך כלל **אינו שמור בטלפון**. הוא מגיע משירות ברשת:

- **Client (לקוח):** האפליקציה שלנו בטלפון. היא זו שיוזמת ושולחת בקשות לקבלת מידע או לביצוע פעולה.
- **Server (שרת):** מחשב מרוחק שמאזין לבקשות, בודק הרשאות, מבצע חישובים או פונה למסד נתונים, ומחזיר תשובה.
- **Web Service (שירות רשת):** שירות תוכנה שניתן לפנות אליו דרך האינטרנט באמצעות ממשק מוסכם. אותו שירות יכול לשרת במקביל אפליקציית Android, אפליקציית iOS, ואתר אינטרנט שכתובים בשפות שונות.
- **API (Application Programming Interface):** "החוזה" שמגדיר מה מותר לבקש מהשירות, באיזו כתובת (URL), באיזו שיטה, ומה צפוי לחזור. איננו צריכים להכיר את הקוד הפנימי של השרת — רק את החוזה שלו. כשממשק כזה זמין דרך הרשת הוא נקרא **Web API**.
- **REST:** סגנון תכנון מקובל ל־Web API שבו המידע מאורגן סביב **משאבים** (Resources) כמו `products` או `users`, וכל בקשה כוללת את כל המידע הדרוש להבנתה. למשל: `products/1` מזהה את המוצר הראשון, ו־`products?length=10` מבקש 10 מוצרים.

| שיטת HTTP | מטרת הפעולה | דוגמת כתובת מול `fake.jsonmockapi.com` |
| :--- | :--- | :--- |
| **`GET`** | קריאת מידע מהשרת | `GET /products/1` או `GET /products?length=10` |
| **`POST`** | יצירת משאב חדש | `POST /products` או `POST /users` |
| **`PUT`** | עדכון משאב קיים (שליחת האובייקט המלא) | `PUT /products/1` |
| **`DELETE`** | מחיקת משאב | `DELETE /products/1` |

> **הבדל חשוב בשירות התרגול:** עמוד התיעוד נמצא בכתובת `jsonmockapi.com/docs`, אך האפליקציה פונה לכתובת השירות עצמו: `https://fake.jsonmockapi.com`. בנוסף, זהו שירות לתרגול — פעולות שינוי (`POST`, `PUT`, `DELETE`) מדמות הצלחה אך אינן שומרות את הנתונים באופן קבוע.

---

## 2. חלוקת האחריות בשלב 1 (תרשים זרימה)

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

## 4. המודל `Product` ותגית `[JsonPropertyName]`

**הסבר לפני קוד:**  
אובייקט C# חי בזיכרון של האפליקציה, אך בעתיד נעביר אותו דרך הרשת כטקסט JSON. כבר בשלב 1 אנו מגדירים את 4 המאפיינים של `Product` (`Id`, `ProductName`, `Price` מסוג `decimal` לדיוק כספי, ו־`Currency`) ומוסיפים לכל מאפיין את התגית `[JsonPropertyName("...")]` מתוך `System.Text.Json.Serialization`. תגית זו קובעת במפורש מהו שם השדה המדויק ב־JSON המתאים לכל מאפיין ב־C#.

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

---

## 5. `BaseViewModel`, `ProductViewModel`, `ProductPage` ו-DI

**הסבר לפני קוד:**  
- **`BaseViewModel`** מממש את `INotifyPropertyChanged` באופן מפורש (3 שורות ברורות בכל setter) ומנהל `IsLoading`, `ErrorMessage` ו־`StatusMessage`.
- **`ProductViewModel`** חושף `ProductName`, `PriceText` (הלוקח את המטבע מהנתונים עצמם ולא מניח שקלים), `Products` (`ObservableCollection<Product>`) ופקודות `ICommand` עם `CanExecute`.
- **`ProductPage.xaml`** קושר את פקדי התצוגה באמצעות Compiled Bindings (`x:DataType="vm:ProductViewModel"`).
- **`MauiProgram.cs`** רושם את ה־ViewModel וה־View במתודות ההרחבה `RegisterViewModels()` ו־`RegisterViews()`.

---

## אימות ובדיקות לשלב 1

- `dotnet build` עובר עם 0 שגיאות ו־0 אזהרות.
- ב־`LearnWebAPI.Tests/ProductViewModelTests.cs` מאומתים: עיצוב `PriceText`, טעינת מוצר קיים/חסר, תקינות `CanExecute` ו־`PropertyChanged`.
- **נקודת ביקורת לתלמיד:** מה ההבדל בין Client ל־Server, ומדוע חשוב שלכל שכבה (`Model`, `ViewModel`, `View`) תהיה אחריות אחת ברורה?
