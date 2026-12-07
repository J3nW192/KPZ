namespace UserActionLogging;

public sealed class ComponentLoggerFactory(Action<string> appendEntry) : LoggerFactory
{
    protected override IActionLogger CreateLogger() => new ComponentLogger(appendEntry);
}

internal sealed class ComponentLogger(Action<string> appendEntry) : IActionLogger
{
    public void Write(string entry) => appendEntry(entry);
}
