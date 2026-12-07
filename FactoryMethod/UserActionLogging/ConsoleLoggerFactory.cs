namespace UserActionLogging;

public sealed class ConsoleLoggerFactory : LoggerFactory
{
    protected override IActionLogger CreateLogger() => new ConsoleLogger();
}

internal sealed class ConsoleLogger : IActionLogger
{
    public void Write(string entry) => Console.WriteLine(entry);
}
