# Декоратор кола

Застосунок Windows Forms на .NET 8. Відкрийте `CircleDecorator.sln` і запустіть `CircleApp`, або виконайте `dotnet run --project CircleApp` у терміналі з цієї папки. У другому випадку ASCII-малюнок з'явиться в тому самому терміналі.

Встановіть радіус від 1 до 20, виберіть «Консоль», «Графічне поле» або обидва варіанти й натисніть «Намалювати». У графічному полі показано контур, центр і відрізок радіуса. Консольний декоратор малює контур символами `*`.

## Діаграма класів

~~~mermaid
classDiagram
    class ICircle {
        <<interface>>
        +Render() CircleGeometry
    }
    class Circle {
        +Render() CircleGeometry
    }
    class CircleGeometry {
        +int Radius
    }
    class CircleDecorator {
        <<abstract>>
        +Render() CircleGeometry
        #Draw(geometry)
    }
    class ConsoleCircleDecorator {
        #Draw(geometry)
    }
    class VisualCircleDecorator {
        #Draw(geometry)
    }
    class ICircleSurface {
        <<interface>>
        +DrawCircle(geometry)
    }
    class CircleCanvas {
        +DrawCircle(geometry)
        +ClearCircle()
    }
    class CircleForm

    ICircle <|.. Circle
    ICircle <|.. CircleDecorator
    CircleDecorator o-- ICircle : обгортає
    CircleDecorator <|-- ConsoleCircleDecorator
    CircleDecorator <|-- VisualCircleDecorator
    Circle ..> CircleGeometry : надає
    CircleDecorator ..> CircleGeometry : передає
    VisualCircleDecorator --> ICircleSurface : малює
    ICircleSurface <|.. CircleCanvas
    CircleForm *-- CircleCanvas
    CircleForm ..> ICircle : формує ланцюжок
~~~

`Circle` повертає геометрію. Кожен декоратор викликає той самий метод обгорнутого об'єкта, додає власне виведення і повертає ту саму геометрію. Коли вибрано обидва варіанти, форма будує ланцюжок `ConsoleCircleDecorator → VisualCircleDecorator → Circle`. Модель і декоратори збираються в окрему бібліотеку `CircleRendering.dll`.
