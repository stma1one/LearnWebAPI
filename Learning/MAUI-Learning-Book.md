# ספר הלמידה — LearnWebAPI (.NET MAUI)

ספר למידה זה מלווה את סדרת הסרטונים **"WebAPI — מהטלפון לשרת ובחזרה"** (מבוסס על [תיעוד JSONMockAPI](https://jsonmockapi.com/docs/)) ומדגים כיצד לבנות אפליקציית .NET MAUI מסודרת בארכיטקטורת MVVM ומתקשרת עם Web API בשלבים מדורגים (ענף Git ייעודי לכל שלב).

---

## מפת דרכים ושלבי הפרויקט (Git Branches)

| שלב | ענף Git | סרטון מלווה | תכולת הקוד בשלב |
| :--- | :--- | :--- | :--- |
| **שלב 1** | `main` | [פרק 01: איך האפליקציה יודעת?](https://youtu.be/VlR5U7ombdw) | `Models`, `ViewModels`, `Views` בלבד (ללא `Services` וללא WebAPI) |
| **שלב 2** | `stage-02-json-serialization` | [פרק 02: מהו JSON?](https://youtu.be/yut5P8Uh8HM) | המרת `Product` ל־JSON ובחזרה (`JsonSerializer`, `JsonSerializerDefaults.Web`) |
| **שלב 3** | `stage-03-http-get` | [פרק 03: מהשרת למסך](https://youtu.be/qiL5FlEBMN8) | `Services/APIConfig`, `ProductApiService`, `HttpClient`, `GET` ו־DI |
| **שלב 4** | `stage-04-http-post` | [פרק 04: מהאפליקציה לשרת](https://youtu.be/0ilheFP89Ng) | `POST`, `StringContent`, `ProductResponse`, `ResponseText` וטיפול בשגיאות |
| **שלב 5** | `stage-05-http-put-delete` | [פרק 05: פעולות עדכון ומחיקה](https://youtu.be/1epzfzE5fwQ) | `PUT`, `DELETE`, אישור מחיקה (`DisplayAlertAsync`) ועדכון רשימה מאובטח |

---

## ארכיטקטורה ותרשימי UML (מעודכן לשלב 4)

בשלב 4 מתווספת מחלקת התגובה `ProductResponse` ושליחת בקשות `HTTP POST` עם `StringContent` וטיפול בשגיאות `401` / `404` / `500`:

```mermaid
flowchart LR
    V["Views / ProductPage.xaml"] <-->|DataBinding & ICommand| VM["ViewModels / ProductViewModel"]
    VM -->|DI: IProductApiService| S["Services / ProductApiService"]
    S -->|GET / POST + JSON| API["fake.jsonmockapi.com"]
    S -->|Serialize / Deserialize| M["Models / Product & ProductResponse"]
```

```mermaid
classDiagram
    class Product {
        +int Id
        +string ProductName
        +decimal Price
        +string Currency
    }
    class BaseViewModel {
        +bool IsLoading
        +string ErrorMessage
        +string StatusMessage
        +event PropertyChanged
        #OnPropertyChanged(string?)
    }
    class ProductViewModel {
        +int ProductId
        +string ProductName
        +decimal Price
        +string Currency
        +string PriceText
        +string ResponseText
        +ObservableCollection~Product~ Products
        +ICommand LoadSampleProductCommand
        +ICommand AddLocalProductCommand
        +ICommand ClearFormCommand
        +ICommand SelectProductCommand
    }
    class ProductPage {
        +ProductPage(ProductViewModel)
    }
    BaseViewModel <|-- ProductViewModel
    ProductViewModel --> Product
    ProductPage --> ProductViewModel
```

---

## אינדקס מדריכי השלבים (עד שלב 4)

1. [שלב 1 — תשתית MVVM והכרת עולם ה-WebAPI](Guides/Stage-01-MVVM-Foundation-Guide.md)
2. [שלב 2 — מהו JSON? (Serialize ו-Deserialize)](Guides/Stage-02-JSON-Serialization-Guide.md)
3. [שלב 3 — מהשרת למסך (HttpClient, ProductApiService ו-DI)](Guides/Stage-03-HTTP-GET-Guide.md)
4. [שלב 4 — מהאפליקציה לשרת (HTTP POST, StringContent ו-ProductResponse)](Guides/Stage-04-HTTP-POST-Guide.md)
