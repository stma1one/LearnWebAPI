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

## שלב 2 (`stage-02-json-serialization` — המרת JSON)

| קובץ בדיקה | רכיב נבדק | תרחיש בדיקה | מטרת הבדיקה |
| :--- | :--- | :--- | :--- |
| `JsonSerializationTests.cs` | `ProductViewModel` | `SerializeProductCommand_ProducesCamelCaseJson` | אימות המרה ל־`camelCase` (`productName`) באמצעות `JsonSerializerDefaults.Web` |
| `JsonSerializationTests.cs` | `ProductViewModel` | `DeserializeProductCommand_IgnoresExtraFieldsAndMatchesCaseInsensitive` | אימות התעלמות משדות נוספים והתאמת שמות ללא תלות ברישיות |
| `JsonSerializationTests.cs` | `ProductViewModel` | `DeserializeProductCommand_MalformedJson_SetsErrorMessage` | אימות טיפול ב־`JsonException` בלי קריסה |
| `JsonSerializationTests.cs` | `ProductViewModel` | `DeserializeProductCommand_EmptyJson_CannotExecute` | אימות ש־`CanExecute` מונע הפעלה על טקסט ריק |

## שלב 3 (`stage-03-http-get` — שכבת Services ובקשות GET)

| קובץ בדיקה | רכיב נבדק | תרחיש בדיקה | מטרת הבדיקה |
| :--- | :--- | :--- | :--- |
| `ProductApiServiceTests.cs` | `ProductApiService` | `GetProductAsync_ValidResponse_DeserializesProduct` | אימות שליחת `GET products/1` ופענוח JSON ל־`Product` |
| `ProductApiServiceTests.cs` | `ProductApiService` | `GetProductsAsync_ValidResponse_ReturnsList` | אימות שליחת `GET products?length=10` ופענוח מערך JSON |
| `ProductApiServiceTests.cs` | `ProductApiService` | `GetProductAsync_NotFound_ThrowsHttpRequestException` | אימות ש־`EnsureSuccessStatusCode()` זורק חריגה בקוד `404` |
| `ProductViewModelTests.cs` | `ProductViewModel` | `LoadProductFromApiAsync_Success_UpdatesDisplayAndResetsIsLoading` | טעינה מהשירות ועדכון `ProductName`, `PriceText` ו־`IsLoading` |
| `ProductViewModelTests.cs` | `ProductViewModel` | `LoadProductFromApiAsync_HttpError_SetsErrorMessageAndResetsIsLoading` | הצגת שגיאה וכיבוי `IsLoading` בכישלון רשת |

## שלב 4 (`stage-04-http-post` — בקשות POST ומחלקת ProductResponse)

| קובץ בדיקה | רכיב נבדק | תרחיש בדיקה | מטרת הבדיקה |
| :--- | :--- | :--- | :--- |
| `ProductApiServiceTests.cs` | `ProductApiService` | `CreateProductAsync_SendsJsonBodyAndReturnsRawResponse` | אימות שליחת `POST products` עם JSON ופענוח `ProductResponse` |
| `ProductApiServiceTests.cs` | `ProductApiService` | `CreateProductAsync_ServerError500_ThrowsHttpRequestException` | אימות טיפול בשגיאת שרת `500` |
| `ProductViewModelTests.cs` | `ProductViewModel` | `CreateProductAsync_ValidInput_UpdatesResponseTextAndDisplay` | אימות עדכון `ResponseText` ותצוגת המוצר לאחר `POST` |
| `ProductViewModelTests.cs` | `ProductViewModel` | `CreateProductAsync_Http500_SetsClearErrorAndResetsIsLoading` | הצגת הודעת שגיאה 500 ואיפוס `IsLoading` בכישלון |
| `ProductViewModelTests.cs` | `ProductViewModel` | `CreateProductCommand_InvalidInput_CannotExecute` | וידוא ש־`CanExecute` חוסם מחיר שלילי או שם ריק |

## שלב 5 (`stage-05-http-put-delete` — בקשות PUT ו-DELETE ואישור מחיקה)

| קובץ בדיקה | רכיב נבדק | תרחיש בדיקה | מטרת הבדיקה |
| :--- | :--- | :--- | :--- |
| `ProductApiServiceTests.cs` | `ProductApiService` | `UpdateProductAsync_SendsPutWithIdInUrlAndFullProductBody` | אימות שליחת `PUT products/1` עם אובייקט מלא ב־JSON |
| `ProductApiServiceTests.cs` | `ProductApiService` | `DeleteProductAsync_SendsDeleteWithoutBodyAndReturnsSuccessMessage` | אימות `DELETE products/1` ללא גוף בקשה וקבלת `Deleted Successfully` |
| `ProductViewModelTests.cs` | `ProductViewModel` | `UpdateProductAsync_Success_UpdatesDisplayAndMatchingListItem` | עדכון המסך והרשימה לאחר הצלחת `PUT` |
| `ProductViewModelTests.cs` | `ProductViewModel` | `DeleteProductAsync_WhenUserCancels_DoesNotCallApiOrModifyList` | וידוא שביטול בדיאלוג אינו שולח בקשת רשת |
| `ProductViewModelTests.cs` | `ProductViewModel` | `DeleteProductAsync_WhenConfirmedAndSucceeds_RemovesItemFromList` | הסרת הפריט מהרשימה לאחר אישור והצלחת השרת |
| `ProductViewModelTests.cs` | `ProductViewModel` | `DeleteProductAsync_WhenServerReturns404_KeepsListUnchangedAndSetsError` | השארת הרשימה ללא שינוי והצגת שגיאה בקוד `404` |

## שלב 6 (`stage-06-auth-login` — התחברות משתמש, JWT ותגית `[JsonPropertyName("expires_in")]`)

| קובץ בדיקה | רכיב נבדק | תרחיש בדיקה | מטרת הבדיקה |
| :--- | :--- | :--- | :--- |
| `AuthApiServiceTests.cs` | `AuthApiService` | `LoginAsync_ValidCredentials_SavesTokenInStorageAndSetsCurrentToken` | אימות `POST auth/login`, שמירת ה־JWT ב־`ITokenStorageService` (`SecureStorage`) וניקויו ב־`Logout` |
| `ProductApiServiceTests.cs` | `ProductApiService` | `GetProductAsync_ValidResponse_DeserializesProduct` | אימות שליפת Token מ־`ITokenStorageService` וצירוף `Authorization: Bearer` בבקשת `GET` |
| `AuthApiServiceTests.cs` | `AuthApiService` | `LoginAsync_Unauthorized401_ReturnsFailureAndClearsToken` | אימות טיפול בקוד `401 Unauthorized` וניקוי האסימון |
| `LoginViewModelTests.cs` | `LoginViewModel` | `LoginAsync_Success_UpdatesTokenUserAndExpiresIn` | עדכון `IsLoggedIn`, `UserName`, `JwtToken` ו־`ExpiresInText` |
| `LoginViewModelTests.cs` | `LoginViewModel` | `LoginAsync_InvalidCredentials_SetsErrorMessage` | הצגת הודעת שגיאה 401 ללא קריסה |
| `LoginViewModelTests.cs` | `LoginViewModel` | `LoginCommand_InvalidEmail_CannotExecute` | וידוא ש־`CanExecute` חוסם אימייל לא תקין |
| `RegisterViewModelTests.cs` | `RegisterViewModel` | `RegisterCommand_MismatchedPasswords_CannotExecute` | וידוא ש־`CanExecute` חוסם סיסמאות לא תואמות |
| `RegisterViewModelTests.cs` | `RegisterViewModel` | `RegisterAsync_ValidForm_SetsCreatedUserSummary` | יצירת משתמש והצגת פרטי `RegisterResponse` |
| `RegisterViewModelTests.cs` | `AuthApiService` | `AuthApiService_RegisterAsync_SendsPostUsersAndMaps201Response` | אימות `POST /users` ומיפוי קוד `201 Created` |

## שלב 7 (`stage-07-image-upload` — העלאת תמונה לשרת ב-`multipart/form-data`)

| קובץ בדיקה | רכיב נבדק | תרחיש בדיקה | מטרת הבדיקה |
| :--- | :--- | :--- | :--- |
| `ImageUploadTests.cs` | `ImageUploadService` | `ImageUploadService_UploadImageAsync_SendsMultipartFormDataWithFileAndDescription` | אימות שליחת `multipart/form-data` עם `file` ושדה `description` |
| `ImageUploadTests.cs` | `ImageUploadViewModel` | `ImageUploadViewModel_CannotUploadBeforeSelectingImage_AndSucceedsAfterLoadSample` | וידוא ש־`CanExecute` חוסם לפני בחירת תמונה ומצליח אחריה |
| `ImageUploadTests.cs` | `ImageUploadViewModel` | `ImageUploadViewModel_ServerError_SetsErrorMessage` | הצגת הודעת שגיאה ואיפוס `IsLoading` בכשלון שרת `500` |
