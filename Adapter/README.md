# Адаптер XML ↔ JSON

Застосунок Windows Forms на .NET 8. Відкрийте `XmlJsonAdapter.sln` і запустіть `ConverterApp`, або виконайте `dotnet run --project ConverterApp` з цієї папки.

1. Виберіть напрямок. Натисніть «Приклад», відкрийте файл або вставте власний текст.
2. Натисніть «Перетворити». Результат з'явиться праворуч.
3. Збережіть результат або натисніть «Перевірити зворотне», щоб перенести його в поле вводу і виконати зворотне перетворення.

## Представлення даних

- **XML → JSON.** Документ перетворюється на об'єкт із маркером `"format": "kpz.xml.v1"` і масивом `nodes`. Елементи мають імена, масив атрибутів і впорядкований масив дочірніх вузлів. Окремі типи вузлів представляють текст, CDATA, коментарі та інструкції обробки. Атрибути зберігаються як рядки. Зворотний напрямок відновлює XML за цим описом.
- **JSON → XML.** Об'єкти, масиви, рядки, числа, логічні значення і `null` представлені різними елементами в просторі імен `urn:kpz:json:v1`. Імена полів зберігаються як атрибути, а символи, які XML не може представити безпосередньо, кодуються в Base64. Зворотний напрямок відновлює типи і структуру JSON.
- Маркер `kpz.xml.v1` та кореневий елемент `{urn:kpz:json:v1}json` зарезервовані для цих представлень. Адаптер переносить дані та їхню структуру. Початкові відступи JSON, спосіб запису сутностей і вихідне кодування XML можуть змінитися. Файли читаються як UTF-8 або в кодуванні, визначеному BOM, а зберігаються як UTF-8. XML із DTD відхиляється.

## Діаграма класів

~~~mermaid
classDiagram
    class ConverterForm
    class ITextConverter {
        <<interface>>
        +Convert(source) string
    }
    class XmlToJsonAdapter {
        +Convert(source) string
    }
    class JsonToXmlAdapter {
        +Convert(source) string
    }
    class XmlJsonCodec {
        +ExportJson(xml) string
        +ExportXml(json) string
    }
    class JsonValueXml {
        +Encode(root) XElement
        +Decode(container, options) string
    }

    ConverterForm ..> ITextConverter : викликає Convert
    ConverterForm ..> XmlToJsonAdapter : вибирає
    ConverterForm ..> JsonToXmlAdapter : вибирає
    ITextConverter <|.. XmlToJsonAdapter
    ITextConverter <|.. JsonToXmlAdapter
    XmlToJsonAdapter ..> XmlJsonCodec : ExportJson
    JsonToXmlAdapter ..> XmlJsonCodec : ExportXml
    XmlJsonCodec ..> JsonValueXml : типізоване XML
~~~

Обидва адаптери приводять методи двонапрямного кодека до інтерфейсу `ITextConverter`. Кодек та адаптери збираються в окрему бібліотеку `FormatAdapters.dll`.
