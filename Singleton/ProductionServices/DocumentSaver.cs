using System.Text;

namespace ProductionServices;

public sealed class DocumentSaver
{
    private static readonly Lazy<DocumentSaver> Singleton = new(() => new DocumentSaver());
    public static DocumentSaver Instance => Singleton.Value;

    public string RepositoryPath { get; } = Path.Combine(AppStorage.Root, "Documents");

    private DocumentSaver() { }

    public IReadOnlyList<string> ListReports()
    {
        Directory.CreateDirectory(RepositoryPath);
        return Directory.GetFiles(RepositoryPath, "production-*.csv").OrderDescending().ToArray();
    }

    public string SaveReport(IReadOnlyList<ProductionEntry> entries)
    {
        Directory.CreateDirectory(RepositoryPath);
        string name = $"production-{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}";
        string path = Path.Combine(RepositoryPath, name + ".csv");
        string temporaryPath = Path.Combine(RepositoryPath, name + ".tmp");

        try
        {
            using (var writer = new StreamWriter(temporaryPath, false, new UTF8Encoding(true)))
            {
                writer.WriteLine("Дата;Продукція;Кількість");
                foreach (var entry in entries)
                {
                    // Keep product names as text when opened in a spreadsheet.
                    string product = entry.Product;
                    if (product.TrimStart().FirstOrDefault() is '=' or '+' or '-' or '@')
                        product = "'" + product;
                    product = product.Replace("\"", "\"\"");
                    writer.WriteLine(FormattableString.Invariant($"""{entry.Date:yyyy-MM-dd};"{product}";{entry.Quantity}"""));
                }
            }

            File.Move(temporaryPath, path);
            return path;
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }
}
