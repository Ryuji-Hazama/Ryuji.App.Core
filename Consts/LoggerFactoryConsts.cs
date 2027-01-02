namespace Ryuji.App.Core.Consts;

/// <summary>
/// Contains constant values used by the LoggerFactory for configuring logging behavior.
/// </summary>
public static class LoggerFactoryConsts
{
    /// <summary>
    /// The default name of the log file used by the LoggerFactory.
    /// </summary>
    public const string DEFAULT_LOG_FILE_NAME = "App.log";
    /// <summary>
    /// The default path to the directory where the log file will be stored.
    /// </summary>
    public const string DEFAULT_LOG_FILE_PATH = "logs";
    /// <summary>
    /// The default minimum log level for the LoggerFactory.
    /// </summary>
    public const LoggerFactory.LogLevel DEFAULT_MIN_LOG_LEVEL = LoggerFactory.LogLevel.INFO;
    /// <summary>
    /// The default maximum log level for the LoggerFactory.
    /// </summary>
    public const LoggerFactory.LogLevel DEFAULT_MAX_LOG_LEVEL = LoggerFactory.LogLevel.FATAL;
    /// <summary>
    /// The default format string to be used for console log messages.
    /// </summary>
    public const string DEFAULT_CONSOLE_LOG_FORMAT = "${level}: ${message}";
    // Why not use ${timestamp:yyyy-MM-dd HH:mm:ss.fff}?
    /// <summary>
    /// The default format string to be used for file log messages.
    /// </summary>
    public const string DEFAULT_FILE_LOG_FORMAT = "${timestamp} [${level}] ${class_path}.${caller}: ${message}";
    /// <summary>
    /// The default format string to be used for timestamps in log messages.
    /// </summary>
    public const string DEFAULT_DATETIME_FORMAT = "yyyy-MM-dd HH:mm:ss.fff";

    /// <summary>
    /// The ANSI escape code for the color used to highlight trace-level log messages.
    /// </summary>
    public const string COLOR_TRACE = "\x1b[90m";
    /// <summary>
    /// The ANSI escape code for the color used to highlight debug-level log messages.
    /// </summary>
    public const string COLOR_DEBUG = "\x1b[32m";
    //bLightBlue
    /// <summary>
    /// The ANSI escape code for the color used to highlight info-level log messages.
    /// </summary>
    public const string COLOR_INFO = "\x1b[96m";
    //bRed
    /// <summary>
    /// The ANSI escape code for the color used to highlight warn-level log messages.
    /// </summary>
    public const string COLOR_WARN = "\x1b[33m";
    //Red
    /// <summary>
    /// The ANSI escape code for the color used to highlight error-level log messages.
    /// </summary>
    public const string COLOR_ERROR = "\x1b[31m";
    //Bold Red
    /// <summary>
    /// The ANSI escape code for the color used to highlight fatal-level log messages.
    /// </summary>
    public const string COLOR_FATAL = "\x1b[1;31m";
    /// <summary>
    /// The ANSI escape code to reset the color formatting back to default.
    /// </summary>
    public const string COLOR_RESET = "\x1b[0m";
}