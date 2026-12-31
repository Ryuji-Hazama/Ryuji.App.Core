namespace Ryuji.App.Core.Containers;

/// <summary>
/// Represents the configuration for the Ryuji.App.Core library.
/// </summary>
public class AppConfig
{
    /// <summary>
    /// The directory path where the application's assemblies are located.
    /// </summary>
    public string AssemblyPath { get; set; } = string.Empty;
    /// <summary>
    /// The file path to the list of component configurations used by the component library.
    /// </summary>
    public string ComponentsList { get; set; } = string.Empty;
}

/// <summary>
/// Represents the configuration for the logging system used by the Ryuji.App.Core library.
/// </summary>
public class LoggerConfig
{
    /// <summary>
    /// The file path to the logging configuration file.
    /// </summary>
    public string? LogConfig { get; set; }
}

/// <summary>
/// Represents the overall configuration for the Ryuji.App.Core library.
/// </summary>
public class Config
{
    /// <summary>
    /// The configuration for the component library.
    /// </summary>
    public AppConfig App { get; set; } = new AppConfig();
    /// <summary>
    /// The configuration for the logging system.
    /// </summary>
    public LoggerConfig Logger { get; set; } = new LoggerConfig();
}
