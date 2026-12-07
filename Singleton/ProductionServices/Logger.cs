namespace ProductionServices;

public sealed class Logger
{
    private static readonly Lazy<Logger> Singleton = new(() => new Logger());
    public static Logger Instance => Singleton.Value;

    private readonly object sync = new();
    public string LogPath { get; } = Path.Combine(AppStorage.Root, "operations.log");

    private Logger() => Directory.CreateDirectory(AppStorage.Root);

    public void Write(string source, string action)
    {
        string line = $"[{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz}] [{source}] {action.ReplaceLineEndings(" ")}";
        lock (sync)
        {
            File.AppendAllText(LogPath, line + Environment.NewLine);
        }
    }
}
