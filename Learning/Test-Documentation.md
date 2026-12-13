# תיעוד בדיקות יחידה — LearnWebAPI (`xunit.v3`)

תיעוד זה מרכז את כלל בדיקות היחידה שנכתבו בפרויקט `LearnWebAPI.Tests` ומאומתות באמצעות `dotnet test`.

## שלב 1 (`main` — תשתית MVVM מקומית)

| קובץ בדיקה | רכיב נבדק | תרחיש בדיקה | מטרת הבדיקה |
| :--- | :--- | :--- | :--- |
| `ArchitectureSmokeTests.cs` | `LearnWebAPI` | `AppProject_ShouldBeReferenceable` | אימות שפרויקט הטסטים מקושר תקין לאפליקציה |
| `ProductViewModelTests.cs` | `ProductViewModel` | `PriceText_FormatsPriceWithProductCurrency` | אימות הצגת המחיר עם המטבע מהנתונים (ולא בשקלים קשיחים) |
| `ProductViewModelTests.cs` | `ProductViewModel` | `LoadSampleProductCommand_ValidId_UpdatesProductNameAndPriceText` | טעינת מוצר קיים מהרשימה המקומית ועדכון המסך |
| `ProductViewModelTests.cs` | `ProductViewModel` | `LoadSampleProductCommand_MissingId_SetsErrorMessage` | הצגת הודעת שגיאה ברורה כאשר המזהה לא קיים |
| `ProductViewModelTests.cs` | `ProductViewModel` | `AddLocalProductCommand_CanExecute_ValidatesInputs` | וידוא ש־`CanExecute` חוסם קלט לא תקין ומאפשר הוספה בקלט תקין |
| `ProductViewModelTests.cs` | `ProductViewModel` | `ProductName_Setter_RaisesPropertyChanged` | וידוא הפעלת אירוע `PropertyChanged` ב־Vanilla MVVM |
