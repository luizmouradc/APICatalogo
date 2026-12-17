namespace APICatalogo.Logging;
public sealed class CustomLoggerProvider(CustomLoggerProviderConfiguration configuration) : ILoggerProvider
{
    private readonly object gate = new();
    public ILogger CreateLogger(string categoryName) => new CustomLogger(categoryName, configuration, gate);
    public void Dispose() { }
}
