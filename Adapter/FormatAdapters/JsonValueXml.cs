using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;

namespace FormatAdapters;

internal static class JsonValueXml
{
    private static readonly XNamespace Namespace = "urn:kpz:json:v1";
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);
    public static XName ContainerName => Namespace + "json";

    public static XElement Encode(JsonElement root) => new(ContainerName, EncodeValue(root));

    public static string Decode(XElement container, JsonSerializerOptions options)
    {
        using var output = new MemoryStream();
        using (var writer = new Utf8JsonWriter(output, new JsonWriterOptions
        {
            Indented = options.WriteIndented,
            Encoder = options.Encoder,
            MaxDepth = XmlJsonCodec.MaxJsonDepth
        }))
        {
            var values = container.Elements().ToArray();
            if (values.Length != 1)
                throw new FormatException("Контейнер JSON має містити одне кореневе значення.");

            WriteValue(writer, values[0], 0);
        }

        return Encoding.UTF8.GetString(output.ToArray());
    }

    private static XElement EncodeValue(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.Object => new XElement(Namespace + "object", value.EnumerateObject().Select(property =>
        {
            var child = EncodeValue(property.Value);
            SetName(child, property.Name);
            return child;
        })),
        JsonValueKind.Array => new XElement(Namespace + "array", value.EnumerateArray().Select(EncodeValue)),
        JsonValueKind.String => EncodeString(value.GetString()!),
        JsonValueKind.Number => new XElement(Namespace + "number", value.GetRawText()),
        JsonValueKind.True or JsonValueKind.False => new XElement(Namespace + "boolean", value.GetRawText()),
        JsonValueKind.Null => new XElement(Namespace + "null"),
        _ => throw new FormatException("Невідомий тип значення JSON.")
    };

    private static XElement EncodeString(string text) => IsXmlText(text)
        ? new XElement(Namespace + "string", text)
        : new XElement(Namespace + "string", new XAttribute("encoding", "base64"), EncodeText(text));

    private static void SetName(XElement element, string name)
    {
        // XML normalizes literal whitespace in attributes, so encode those keys as well.
        if (IsXmlText(name) && !name.Any(character => character is '\r' or '\n' or '\t'))
            element.SetAttributeValue("name", name);
        else
            element.SetAttributeValue("name64", EncodeText(name));
    }

    private static void WriteValue(Utf8JsonWriter writer, XElement element, int depth)
    {
        if (depth > XmlJsonCodec.MaxJsonDepth || element.Name.Namespace != Namespace)
            throw new FormatException("Некоректний тип або надмірна вкладеність значень JSON.");

        var children = element.Elements();
        if (element.Name.LocalName is not ("object" or "array") && children.Any())
            throw new FormatException("Просте значення JSON не може містити вкладених елементів.");

        switch (element.Name.LocalName)
        {
            case "object":
                writer.WriteStartObject();
                foreach (var child in children)
                {
                    string? name = (string?)child.Attribute("name");
                    string? encoded = (string?)child.Attribute("name64");
                    if ((name is null) == (encoded is null))
                        throw new FormatException("Поле об'єкта повинно мати одне ім'я.");

                    writer.WritePropertyName(name ?? DecodeText(encoded!));
                    WriteValue(writer, child, depth + 1);
                }
                writer.WriteEndObject();
                break;
            case "array":
                writer.WriteStartArray();
                foreach (var child in children)
                    WriteValue(writer, child, depth + 1);
                writer.WriteEndArray();
                break;
            case "string":
                writer.WriteStringValue((string?)element.Attribute("encoding") switch
                {
                    null => element.Value,
                    "base64" => DecodeText(element.Value),
                    _ => throw new FormatException("Невідоме кодування рядка.")
                });
                break;
            case "number":
                using (var number = JsonDocument.Parse(element.Value))
                {
                    if (number.RootElement.ValueKind != JsonValueKind.Number)
                        throw new FormatException("Очікувалося число JSON.");
                    writer.WriteRawValue(number.RootElement.GetRawText());
                }
                break;
            case "boolean":
                writer.WriteBooleanValue(element.Value switch
                {
                    "true" => true,
                    "false" => false,
                    _ => throw new FormatException("Логічне значення має бути true або false.")
                });
                break;
            case "null" when string.IsNullOrWhiteSpace(element.Value):
                writer.WriteNullValue();
                break;
            default:
                throw new FormatException($"Невідомий тип значення JSON: {element.Name.LocalName}.");
        }
    }

    private static string EncodeText(string value) => System.Convert.ToBase64String(StrictUtf8.GetBytes(value));

    private static string DecodeText(string value) => StrictUtf8.GetString(System.Convert.FromBase64String(value));

    private static bool IsXmlText(string text)
    {
        try
        {
            XmlConvert.VerifyXmlChars(text);
            return !text.Contains('\r');
        }
        catch (XmlException)
        {
            return false;
        }
    }
}
