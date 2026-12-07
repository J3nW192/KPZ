namespace FormatAdapters;

public interface ITextConverter
{
    string Convert(string source);
}

public sealed class XmlToJsonAdapter : ITextConverter
{
    public string Convert(string source) => XmlJsonCodec.ExportJson(source);
}

public sealed class JsonToXmlAdapter : ITextConverter
{
    public string Convert(string source) => XmlJsonCodec.ExportXml(source);
}
