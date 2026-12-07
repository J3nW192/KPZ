namespace ProductionServices;

public static class AppStorage
{
    public static string Root { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "KPZ", "ProductionAccounting");
}
