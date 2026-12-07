# Читач електронних книг · Proxy

Застосунок Windows Forms на .NET 8. Відкрийте `BookReader.sln` у Visual Studio та запустіть `ReaderApp`, або виконайте `dotnet run --project ReaderApp` у цій папці.

1. Залиште демонстраційну книгу «Маяк біля затоки» або виберіть власний TXT-файл. Рядок стану покаже, що проксі ще не читав файл.
2. Натисніть «До сторінки», щоб відкрити першу сторінку. Гортайте кнопками «Назад» і «Далі» або вводьте номер сторінки. При повторному перегляді зростає лічильник звернень до кешу.
3. Введіть, наприклад, `маяк` або `старий маяк`. Виберіть збіг і натисніть «Перейти до збігу» або двічі клацніть результат.

TXT читається як UTF-8 або в кодуванні, визначеному BOM. Сторінки мають приблизно 1400 символів із поділом поблизу пробілу. Пошук нечутливий до регістру, розпізнає цілі слова та фрази через переноси рядків і межі сторінок. Для збігу на кількох сторінках список показує діапазон, а читач відкриває і підсвічує початок збігу.

## Діаграма класів

~~~mermaid
classDiagram
    class ReaderForm
    class IBook {
        <<interface>>
        +int PageCount
        +ReadPage(pageNumber) BookPage
        +Search(query) IReadOnlyList~SearchHit~
    }
    class BookProxy {
        +bool IsLoaded
        +CacheStatus
        +ReadPage(pageNumber) BookPage
        +Search(query) IReadOnlyList~SearchHit~
    }
    class TextBook {
        +ReadPage(pageNumber) BookPage
        +Search(query) IReadOnlyList~SearchHit~
    }
    class BookPage {
        +int Number
        +string Text
    }
    class SearchHit {
        +int PageNumber
        +int EndPageNumber
        +int Offset
        +int HighlightLength
        +string Preview
    }

    ReaderForm ..> IBook : читання і пошук
    ReaderForm *-- BookProxy : кеш і діагностика
    IBook <|.. BookProxy
    IBook <|.. TextBook
    BookProxy *-- "0..1" TextBook : ліниво створює
    BookProxy o-- BookPage : кешує
    TextBook ..> BookPage : створює
    TextBook ..> SearchHit : знаходить
~~~

`BookProxy` реалізує той самий інтерфейс `IBook`, що й `TextBook`. За першим запитом реальний об'єкт один раз читає та індексує книгу. Проксі повертає вже переглянуті сторінки з кешу, а пошук делегує реальному об'єкту. Класи збираються в окрему бібліотеку `BookAccess.dll`.
