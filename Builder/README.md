# Будівельник і Прототип ліхтарів

Приклад патернів **Builder** і **Prototype** для Windows Forms на .NET 8. Відкрийте `FlashlightWorkshop.sln` у Visual Studio та запустіть `FlashlightApp` або виконайте `dotnet run --project FlashlightApp` з цієї папки.

Оберіть конфігурацію: кишенькову, туристичну або майстерневу. Натискайте «Наступний крок», щоб установити корпус, джерело світла, живлення та перемикач. Після кожного кроку форма показує встановлену деталь і прогрес. П'ятий крок повертає готовий ліхтар. Кнопка «Почати спочатку» або вибір іншої конфігурації створює новий процес складання.

Після складання готовий ліхтар автоматично додається до списку прототипів. Відкрийте «Копії ліхтарів», виберіть прототип, задайте кількість від 1 до 1000 і натисніть «Створити копії». Операцію можна повторювати. Кожна копія має окремий номер, посилання на номер прототипу та ті самі характеристики. Натисніть на копію, щоб переглянути її характеристики. Прототипи та копії зберігаються протягом сеансу.

**Діаграма класів**

~~~mermaid
classDiagram
    direction TB
    class WorkshopForm {
        -AssemblyDirector director
    }
    class CopiesForm {
        -CreateCopies()
    }
    class FlashlightCopy {
        +int Number
        +int PrototypeNumber
        +Flashlight Item
    }
    class IPrototype~T~ {
        <<interface>>
        +Clone() T
    }
    class AssemblyDirector {
        +int CompletedSteps
        +FlashlightParts Preview
        +Flashlight Result
        +Advance() bool
    }
    class IFlashlightBuilder {
        <<interface>>
        +FlashlightParts Preview
        +AddBody()
        +AddLight()
        +AddPower()
        +AddSwitch()
        +Build() Flashlight
    }
    class ConfiguredFlashlightBuilder {
        <<abstract>>
    }
    class PocketFlashlightBuilder
    class HikingFlashlightBuilder
    class WorkshopFlashlightBuilder
    class FlashlightParts {
        +string Body
        +string Light
        +string Power
        +string Switch
    }
    class Flashlight {
        +string Name
        +string Body
        +string Light
        +string Power
        +string Switch
    }
    WorkshopForm *-- AssemblyDirector
    WorkshopForm ..> CopiesForm : відкриває
    WorkshopForm o-- Flashlight : зібрані прототипи
    CopiesForm ..> IPrototype : викликає Clone
    CopiesForm ..> FlashlightCopy : створює
    FlashlightCopy *-- Flashlight : окремий екземпляр
    IPrototype <|.. Flashlight
    WorkshopForm ..> PocketFlashlightBuilder : створює
    WorkshopForm ..> HikingFlashlightBuilder : створює
    WorkshopForm ..> WorkshopFlashlightBuilder : створює
    AssemblyDirector --> IFlashlightBuilder : викликає кроки
    IFlashlightBuilder <|.. ConfiguredFlashlightBuilder
    ConfiguredFlashlightBuilder <|-- PocketFlashlightBuilder
    ConfiguredFlashlightBuilder <|-- HikingFlashlightBuilder
    ConfiguredFlashlightBuilder <|-- WorkshopFlashlightBuilder
    ConfiguredFlashlightBuilder *-- FlashlightParts : зберігає стан
    ConfiguredFlashlightBuilder ..> Flashlight : створює результат
~~~

Форма вибирає конкретного будівельника. `AssemblyDirector` задає послідовність кроків через `IFlashlightBuilder`, а конкретні будівельники визначають, які деталі встановлювати. Готовий `Flashlight` реалізує `IPrototype<Flashlight>`. Форма копіювання викликає `Clone()` для кожного екземпляра, а властивості ліхтаря містять незмінні рядки. Логіка обох патернів збирається в окрему бібліотеку `FlashlightBuilder.dll`.
