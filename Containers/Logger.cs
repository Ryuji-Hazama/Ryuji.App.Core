using Ryuji.App.Core.Consts;
using Ryuji.App.Core.LoggerFactory;

namespace Ryuji.App.Core.Containers;

/// <summary>
/// Represents the configuration file structure for the logging system, including outputs and namespaces specific settings.
/// </summary>
public class ConfigurationFile
{
    /// <summary>
    /// A list of output configurations for the logging system.
    /// </summary>
    public List<Output> Outputs { get; set; } = new List<Output>();

    /// <summary>
    /// A list of namespace-specific configurations for the logging system.
    /// </summary>
    public List<NameSpace> NameSpaces { get; set; } = new List<NameSpace>();

    /// <summary>
    /// Represents an individual output configuration for the logging system.
    /// </summary>
    public class Output
    {
        /// <summary>
        /// The type of the output either "Console" or "File".
        /// </summary>
        public object Type { get; set; } = "Unset";
        /// <summary>
        /// The name of the log file to be used when the output type is "File".
        /// Default value is specified in LoggerFactoryConsts.DEFAULT_LOG_FILE_NAME.
        /// </summary>
        public string LogFileName { get; set; } = LoggerFactoryConsts.DEFAULT_LOG_FILE_NAME;
        /// <summary>
        /// The path of the directory where the log file will be stored when the output type is "File".
        /// Default value is specified in LoggerFactoryConsts.DEFAULT_LOG_FILE_PATH.
        /// </summary>
        public string LogFilePath { get; set; } = LoggerFactoryConsts.DEFAULT_LOG_FILE_PATH;
        /// <summary>
        /// The mode of the log file: "Append", "Overwrite" or "Daily".
        /// </summary>
        public object Mode { get; set; } = LogFileMode.Append.ToString();
        /// <summary>
        /// The minimum log level to output for this specific output configuration.
        /// </summary>
        public object MinLogLevel { get; set; } = LogLevel.TRACE.ToString();
        /// <summary>
        /// The maximum log level to output for this specific output configuration.
        /// </summary>
        public object MaxLogLevel { get; set; } = LogLevel.FATAL.ToString();
        /// <summary>
        /// The maximum file size for the log file when the output type is "File".
        /// </summary>
        public object MaxFileSize { get; set; } = -1;

        // If the Type is int, it represents the maximum file size in bytes.
        // If the Type is string, it can be a human-readable format like "10MB", "1GB", etc.
        // A value of -1 indicates no limit on the file size.

        /* public int FileMaxCount { get; set; } = 0; */

        /// <summary>
        /// The format string to be used for the log messages.
        /// </summary>
        public string? Format { get; set; }
        // ${pid} -> Process ID
        // ${timestamp} -> Current timestamp
        // ${level} -> Log level
        // ${class_path} -> Full class path including namespace
        // ${caller} -> The method or function that called the logger.
        // ${line} -> The line number in the source code where the log was generated.
        // ${message} -> The log message content

        /// <summary>
        /// The format string to be used for the timestamp in the log messages.
        /// </summary>
        public string? TimestampFormat { get; set; }
        // Use standard .NET date and time format strings for the timestamp format.

        /// <summary>
        /// Indicates whether color highlighting is enabled for the log output. (Effective only for console output or outputs "mojibake" string in the file output.)
        /// </summary>
        public bool ColorHighlight { get; set; } = true;
    }

    /// <summary>
    /// Represents an individual namespace-specific configuration for the logging system.
    /// </summary>
    public class NameSpace
    {
        /// <summary>
        /// The name of the namespace for which this configuration applies.
        /// </summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>
        /// The minimum log level to output for this specific namespace configuration.
        /// </summary>
        public object MinLogLevel { get; set; } = LogLevel.TRACE.ToString();
        /// <summary>
        /// The maximum log level to output for this specific namespace configuration.
        /// </summary>
        public object MaxLogLevel { get; set; } = LogLevel.FATAL.ToString();
    }
}

/// <summary>
/// Represents the configuration for an individual output in the logging system. This class will be used in the Logger class instance to configure the output behavior.
/// </summary>
public class OutputConfig
{
    /// <summary>
    /// Indicates whether the output is directed to the console.
    /// </summary>
    public bool IsConsole { get; set; } = true;
    /// <summary>
    /// Indicates whether color highlighting is enabled for the log output. (Effective only for console output or outputs "mojibake" string in the file output.)
    /// </summary>
    public bool ColorHighlight { get; set; } = true;
    /// <summary>
    /// The name of the log file to which the output is directed.
    /// </summary>
    public string LogFileName { get; set; } = string.Empty;
    /// <summary>
    /// The path to the directory where the log file will be stored.
    /// </summary>
    public string LogFilePath { get; set; } = string.Empty;
    /// <summary>
    /// The mode in which the log file will be opened (e.g., append, overwrite).
    /// </summary>
    public LogFileMode Mode { get; set; } = LogFileMode.Append;
    /// <summary>
    /// The minimum log level to output for this specific output configuration.
    /// </summary>
    public LogLevel MinLogLevel { get; set; } = LogLevel.TRACE;
    /// <summary>
    /// The maximum log level to output for this specific output configuration.
    /// </summary>
    public LogLevel MaxLogLevel { get; set; } = LogLevel.FATAL;
    /// <summary>
    /// The format string to be used for the log messages.
    /// </summary>
    public string Format { get; set; } = LoggerFactoryConsts.DEFAULT_FILE_LOG_FORMAT;
    /// <summary>
    /// The format string to be used for the timestamp in the log messages.
    /// </summary>
    public string TimestampFormat { get; set; } = LoggerFactoryConsts.DEFAULT_DATETIME_FORMAT;
    /// <summary>
    /// The maximum size of the log file in bytes before it is rolled over or truncated.
    /// </summary>
    public long MaxFileSize { get; set; } = 0;
}

/// <summary>
/// Represents the configuration for a specific namespace in the logging system.
/// </summary>
public class NameSpace
{
    /// <summary>
    /// The name of the namespace for which this configuration applies.
    /// </summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// The minimum log level to output for this specific namespace configuration.
    /// </summary>
    public LogLevel MinLogLevel { get; set; } = LogLevel.TRACE;
    /// <summary>
    /// The maximum log level to output for this specific namespace configuration.
    /// </summary>
    public LogLevel MaxLogLevel { get; set; } = LogLevel.FATAL;
}