# Генератор гірлянд · Легковаговик

Застосунок Windows Forms на .NET 8. Відкрийте `GarlandWorkshop.sln` у Visual Studio та запустіть `GarlandApp`, або виконайте `dotnet run --project GarlandApp` з цієї папки.

1. Виберіть від 1 до 120 лампочок і повторюваний або випадковий порядок. Натисніть «Згенерувати».
2. Натисніть на лампочку на схемі або введіть її номер у полі «Позиція». Під схемою видно її стан і кількість позицій, що посилаються на той самий об'єкт типу.
3. Натисніть «Вимкнути» або «Увімкнути». Стан змінюється лише для вибраної позиції.

Фабрика створює один незмінний `BulbStyle` для кожного з чотирьох фіксованих типів: бурштинового, коралового, м'ятного й блакитного. Колір і назва належать спільному об'єкту, а номер і стан живлення зберігаються окремо в `BulbPlacement`. Наприклад, у повторюваній гірлянді з 24 лампочок буде 24 позиції та лише 4 спільні об'єкти.

Модель і реалізація патерну збираються в окрему бібліотеку `GarlandModel.dll`.

## Діаграма класів

~~~mermaid
classDiagram
    class GarlandForm
    class GarlandCanvas
    class GarlandGenerator {
        +Generate(count, order) IReadOnlyList~BulbPlacement~
    }
    class BulbFactory {
        +Get(kind) BulbStyle
    }
    class BulbStyle {
        +BulbKind Kind
        +string Name
        +int Rgb
    }
    class BulbPlacement {
        +int Position
        +bool IsOn
        +Toggle()
    }
    class BulbKind {
        <<enumeration>>
        Amber
        Coral
        Mint
        Blue
    }
    class GarlandOrder {
        <<enumeration>>
        Repeating
        Random
    }

    GarlandForm *-- GarlandCanvas
    GarlandForm *-- BulbFactory
    GarlandForm *-- GarlandGenerator
    GarlandForm o-- BulbPlacement : поточна гірлянда
    GarlandCanvas ..> BulbPlacement : відображає
    GarlandGenerator --> BulbFactory : отримує спільний тип
    GarlandGenerator ..> BulbPlacement : створює позиції
    GarlandGenerator ..> GarlandOrder
    BulbFactory *-- "4" BulbStyle : зберігає
    BulbPlacement "0..*" --> "1" BulbStyle : використовує
    BulbStyle --> BulbKind
~~~
