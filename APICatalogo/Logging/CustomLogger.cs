namespace APICatalogo.Logging;
public sealed class CustomLogger(string category, CustomLoggerProviderConfiguration configuration, object gate) : ILogger
{
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
    public bool IsEnabled(LogLevel level) => level != LogLevel.None && level >= configuration.LogLevel;
    public void Log<TState>(LogLevel level, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(level)) return;
        lock (gate)
        {
            try
            {
                var path = System.IO.Path.GetFullPath(configuration.Path);
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);
                File.AppendAllText(path, $"{DateTimeOffset.Now:O} [{level}] {category}: {formatter(state, exception)} {exception}{Environment.NewLine}");
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
