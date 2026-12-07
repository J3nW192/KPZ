namespace UserActionLogging;

public abstract class LoggerFactory
{
    public void LogAction(string action)
    {
        IActionLogger logger = CreateLogger();
        logger.Write($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {action}");
    }

    protected abstract IActionLogger CreateLogger();
}
