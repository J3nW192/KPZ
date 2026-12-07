# Будівельник ліхтарів

Приклад патерну **Builder** для Windows Forms на .NET 8. Відкрийте `FlashlightWorkshop.sln` у Visual Studio та запустіть `FlashlightApp` або виконайте `dotnet run --project FlashlightApp` з цієї папки.

Оберіть конфігурацію: кишенькову, туристичну або майстерневу. Натискайте «Наступний крок», щоб установити корпус, джерело світла, живлення та перемикач. Після кожного кроку форма показує встановлену деталь і прогрес. П'ятий крок повертає готовий ліхтар. Кнопка «Почати спочатку» або вибір іншої конфігурації створює новий процес складання.

**Діаграма класів**

~~~mermaid
classDiagram
    direction TB
    class WorkshopForm {
        -AssemblyDirector director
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

Форма вибирає конкретного будівельника. `AssemblyDirector` задає послідовність кроків через `IFlashlightBuilder`, а конкретні будівельники визначають, які деталі встановлювати. Логіка патерну збирається в окрему бібліотеку `FlashlightBuilder.dll`.
