namespace UserActionLogging;

public sealed class FileLoggerFactory(string path) : LoggerFactory
{
    protected override IActionLogger CreateLogger() => new FileLogger(path);
}

internal sealed class FileLogger(string path) : IActionLogger
{
    public void Write(string entry) => File.AppendAllText(path, entry + Environment.NewLine);
}
