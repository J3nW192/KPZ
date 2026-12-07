using System.Text.Json;
using System.Xml;
using System.Xml.Linq;

namespace FormatAdapters;

internal static class XmlJsonCodec
{
    internal const int MaxJsonDepth = 256;
    private const int MaxXmlTreeDepth = 80;
    internal const string XmlFormat = "kpz.xml.v1";
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.Create(System.Text.Unicode.UnicodeRanges.All),
        MaxDepth = MaxJsonDepth
    };

    public static string ExportJson(string xml)
    {
        using var input = new StringReader(xml);
        using var reader = XmlReader.Create(input, new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        });
        var document = XDocument.Load(reader, LoadOptions.PreserveWhitespace);

        if (document.Root?.Name == JsonValueXml.ContainerName)
            return JsonValueXml.Decode(document.Root, JsonOptions);

        var nodes = document.Nodes().Select(node => EncodeXmlNode(node, 0)).ToArray();
        return JsonSerializer.Serialize(new
        {
            format = XmlFormat,
            standalone = document.Declaration?.Standalone,
            nodes
        }, JsonOptions);
    }

    public static string ExportXml(string json)
    {
        using var input = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = MaxJsonDepth });
        var root = input.RootElement;

        if (root.ValueKind == JsonValueKind.Object &&
            root.TryGetProperty("format", out var format) && format.ValueKind == JsonValueKind.String &&
            format.GetString() == XmlFormat)
        {
            var document = new XDocument(root.GetProperty("nodes").EnumerateArray()
                .Select(node => DecodeXmlNode(node, 0)));
            if (document.Root is null)
                throw new FormatException("В описі XML відсутній кореневий елемент.");

            if (root.TryGetProperty("standalone", out var standalone) && standalone.ValueKind != JsonValueKind.Null)
            {
                string value = standalone.GetString() ?? "";
                if (value is not ("yes" or "no"))
                    throw new FormatException("Поле standalone має містити yes або no.");
                document.Declaration = new XDeclaration("1.0", "utf-8", value);

            }

            return WriteXml(document, indent: false);
        }

        return WriteXml(new XDocument(JsonValueXml.Encode(root)), indent: true);
    }

    private static string WriteXml(XDocument document, bool indent)
    {
        using var output = new StringWriter(System.Globalization.CultureInfo.InvariantCulture);
        using (var writer = XmlWriter.Create(output, new XmlWriterSettings
        {
            OmitXmlDeclaration = true,
            Indent = indent,
            NewLineHandling = NewLineHandling.Entitize
        }))
        {
            document.Save(writer);
        }

        return document.Declaration?.ToString() + output.ToString();
    }

    private static object EncodeXmlNode(XNode node, int depth)
    {
        CheckXmlDepth(depth);
        return node switch
        {
            XElement element => new
            {
                kind = "element",
                name = element.Name.ToString(),
                attributes = element.Attributes()
                    .Select(attribute => new { name = attribute.Name.ToString(), value = attribute.Value }).ToArray(),
                children = element.Nodes().Select(child => EncodeXmlNode(child, depth + 1)).ToArray()
            },
            XCData data => new { kind = "cdata", value = data.Value },
            XText text => new { kind = "text", value = text.Value },
            XComment comment => new { kind = "comment", value = comment.Value },
            XProcessingInstruction instruction => new
            {
                kind = "instruction",
                name = instruction.Target,
                value = instruction.Data
            },
            _ => throw new FormatException($"Непідтримуваний вузол XML: {node.NodeType}.")
        };
    }

    private static XNode DecodeXmlNode(JsonElement node, int depth)
    {
        CheckXmlDepth(depth);
        return RequiredString(node, "kind") switch
        {
            "element" => new XElement(
                XName.Get(RequiredString(node, "name")),
                node.GetProperty("attributes").EnumerateArray().Select(attribute =>
                    new XAttribute(XName.Get(RequiredString(attribute, "name")), RequiredString(attribute, "value"))),
                node.GetProperty("children").EnumerateArray().Select(child => DecodeXmlNode(child, depth + 1))),
            "cdata" => new XCData(RequiredString(node, "value")),
            "text" => new XText(RequiredString(node, "value")),
            "comment" => new XComment(RequiredString(node, "value")),
            "instruction" => new XProcessingInstruction(RequiredString(node, "name"), RequiredString(node, "value")),
            _ => throw new FormatException("Невідомий тип вузла в JSON-описі XML.")
        };
    }

    private static string RequiredString(JsonElement node, string name) =>
        node.GetProperty(name).GetString() ?? throw new FormatException($"Поле {name} має містити рядок.");

    private static void CheckXmlDepth(int depth)
    {
        if (depth > MaxXmlTreeDepth)
            throw new FormatException($"Вкладеність XML перевищує {MaxXmlTreeDepth} рівнів.");
    }
}
