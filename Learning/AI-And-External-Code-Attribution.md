# תיעוד מקורות חיצוניים וייחוס קוד — LearnWebAPI

## סדרת הסרטונים המקורית (מקור פדגוגי ראשי)
- Simon, T. (2026). *WebAPI - episode 01: איך האפליקציה יודעת?* [Video]. YouTube. [https://youtu.be/VlR5U7ombdw](https://youtu.be/VlR5U7ombdw)
- Simon, T. (2026). *WebAPI - episode 02: מהו JSON?* [Video]. YouTube. [https://youtu.be/yut5P8Uh8HM](https://youtu.be/yut5P8Uh8HM)
- Simon, T. (2026). *WebAPI - episode 03: מהשרת למסך* [Video]. YouTube. [https://youtu.be/qiL5FlEBMN8](https://youtu.be/qiL5FlEBMN8)
- Simon, T. (2026). *WebAPI - episode 04: מהאפליקציה לשרת* [Video]. YouTube. [https://youtu.be/0ilheFP89Ng](https://youtu.be/0ilheFP89Ng)
- Simon, T. (2026). *WebAPI - episode 05: פעולות עדכון ומחיקה* [Video]. YouTube. [https://youtu.be/1epzfzE5fwQ](https://youtu.be/1epzfzE5fwQ)

## שירותי API ותיעוד רשמי
- JSONMockAPI. (2026). *JSONMockAPI Documentation*. [https://jsonmockapi.com/docs/](https://jsonmockapi.com/docs/)
- Microsoft. (2026). *.NET MAUI Documentation*. Microsoft Learn. [https://learn.microsoft.com/en-us/dotnet/maui/](https://learn.microsoft.com/en-us/dotnet/maui/)
- Microsoft. (2026). *System.Text.Json Serialization Overview*. Microsoft Learn. [https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/overview](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/overview)

## יומן שילוב כלי AI בבניית המאגר
- **שלב 1 (`main`):** יצירת תשתית MVVM (`Product`, `BaseViewModel`, `ProductViewModel`, `ProductPage`), בדיקות יחידה `xunit.v3` ותיעוד שלב 1.
- **שלב 2 (`stage-02-json-serialization`):** הוספת מעבדת JSON (`Serialize` / `Deserialize`), בדיקות `JsonSerializationTests` ומדריך שלב 2.
- **שלב 3 (`stage-03-http-get`):** הוספת `Services/APIConfig.cs`, `IProductApiService`, `ProductApiService` (`GET`), רישום Singleton ב־DI, בדיקות `ProductApiServiceTests` ומדריך שלב 3.
- **שלב 4 (`stage-04-http-post`):** הוספת `Models/ProductResponse.cs`, `CreateProductAsync` (`POST` + `StringContent`), טיפול בשגיאות `401`/`404`/`500`, בדיקות `POST` ומדריך שלב 4.
- **שלב 5 (`stage-05-http-put-delete`):** הוספת `UpdateProductAsync` (`PUT`), `DeleteProductAsync` (`DELETE`), `IDialogService`/`DialogService` (`DisplayAlertAsync`), בדיקות CRUD מלאות ומדריך שלב 5.
- **שלב 6 (`stage-06-auth-login`):** הוספת תגיות `[JsonPropertyName]` לכל המודלים, מימוש מסך ושירות התחברות (`AuthApiService`, `LoginViewModel`, `LoginPage`), בדיקות יחידה `AuthApiServiceTests`/`LoginViewModelTests`, וצילומי מסך חיים באמצעות MAUI DevFlow (ללא HTML mockups).
- **שלב 7 (`stage-07-image-upload`):** הוספת `ImageUploadModels`, `ImageUploadService` (`MultipartFormDataContent` + `StreamContent` + `PickPhotosAsync`), `ImageUploadViewModel`, `ImageUploadPage`, בדיקות `ImageUploadTests` ומדריך שלב 7.
