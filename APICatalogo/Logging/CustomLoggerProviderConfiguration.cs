namespace APICatalogo.Logging;
public sealed class CustomLoggerProviderConfiguration
{
    public LogLevel LogLevel { get; init; } = LogLevel.Warning;
    public string Path { get; init; } = "logs/api.log";
}
