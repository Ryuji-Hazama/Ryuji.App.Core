using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Ryuji.App.Core.LoggerFactory;

#region LogLevel Enum

/// <summary>
/// Represents the severity level of a log message.
/// TRACE, DEBUG, INFO, WARN, ERROR, FATAL, *ALL*, *NONE*
/// </summary>
public enum LogLevel
{
    /// <summary>
    /// Represents no logging.
    /// </summary>
    NONE,   // Unofficial
    /// <summary>
    /// Represents the most detailed log level, typically used for tracing the flow of the application.
    /// </summary>
    TRACE,
    /// <summary>
    /// Represents a debug log level, used for general debugging information.
    /// </summary>
    DEBUG,
    /// <summary>
    /// Represents an informational log level, used for general information about the application's operation.
    /// </summary>
    INFO,
    /// <summary>
    /// Represents a warning log level, used for potentially harmful situations.
    /// </summary>
    WARN,
    /// <summary>
    /// Represents an error log level, used for error events that might still allow the application to continue running.
    /// </summary>
    ERROR,
    /// <summary>
    /// Represents a fatal log level, used for very severe error events that will presumably lead the application to crash.
    /// </summary>
    FATAL,
    /// <summary>
    /// Represents all log levels, typically used to enable logging for all levels.
    /// </summary>
    ALL    // Unofficial
}

#endregion LogLevel Enum

#region Logger Class

/// <summary>
/// Main logger class responsible for handling log messages and directing them to the appropriate outputs.
/// </summary>
public partial class Logger : ILogger
{
    #region Class Members

    private readonly string Source;
    /// <summary>
    /// Gets or sets the configuration for the logger, including output settings and log level thresholds.
    /// </summary>
    public ILoggerConfiguration Config { get; set; }

    #endregion Class Members

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="Logger"/> class with the specified source.
    /// </summary>
    /// <param name="source">The source or category of the log messages. This will be replaced with {class_path} in the log output. Use System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.ToString() to get the full class path.</param>
    /// <param name="config">The logger configuration to use. If null, a default configuration will be created.</param>
    public Logger(string source, ILoggerConfiguration? config = null)
    {
        Source = source;
        Config = config ?? new LoggerConfiguration();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Logger"/> class with the specified source and configuration path.
    /// </summary>
    /// <param name="source">The source or category of the log messages. This will be replaced with {class_path} in the log output. Use System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.ToString() to get the full class path.</param>
    /// <param name="config_path">The path to the logger configuration file.</param>
    public Logger(string source, string config_path)
    {
        Source = source;
        Config = new LoggerConfiguration(config_path);
    }

    #endregion Constructor

    #region Private Methods

    private void Log(LogLevel level, object message, int caller_depth = 2, int caller_line_number = 0)
    {
        StackFrame? caller_frame = new StackTrace().GetFrame(caller_depth);

        LogToConsole(level, caller_frame, caller_line_number, message);
        OutputToFile(level, caller_frame, caller_line_number, message);
    }

    private void LogError(LogLevel level, object message, Exception ex, int caller_line_number)
    {
        Log(level, message, 3, caller_line_number);
        Log(level, ex.ToString(), 3, caller_line_number);
    }

    private void LogToConsole(LogLevel level, StackFrame? caller_frame, int caller_line_number, object message)
    {
        string target_namespace = $"{Source}.{GetCallerMethodName(caller_frame)}";
        LogLevel console_min_log_level = Config.FindMinLogLevel(Config.ConsoleOutput.MinLogLevel, target_namespace);
        LogLevel console_max_log_level = Config.FindMaxLogLevel(Config.ConsoleOutput.MaxLogLevel, target_namespace);

        if (level >= console_min_log_level && level <= console_max_log_level)
        {
            string logMessage = FormatLogMessage(Config.ConsoleOutput, level, caller_frame, caller_line_number, message);
            Console.WriteLine(logMessage);
        }
    }

    private string GetCallerMethodName(StackFrame? caller_frame)
    {
        return caller_frame?.GetMethod()?.Name ?? "Unknown";
    }

    #endregion Private Methods

    #region Public Methods

    /// <summary>
    /// Logs a trace message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="line">The line number from which the log method was called.</param>
    public void Trace(object message, [CallerLineNumber] int line = 0) => Log(LogLevel.TRACE, message, caller_line_number: line);

    /// <summary>
    /// Logs a trace message with an exception. The exception message and stack trace will be included in the log output.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="ex">The exception to log.</param>
    /// <param name="line">The line number from which the log method was called.</param>
    public void Trace(object message, Exception ex, [CallerLineNumber] int line = 0) => LogError(LogLevel.TRACE, message, ex, line);

    /// <summary>
    /// Logs a debug message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="line">The line number from which the log method was called.</param>
    public void Debug(object message, [CallerLineNumber] int line = 0) => Log(LogLevel.DEBUG, message, caller_line_number: line);

    /// <summary>
    /// Logs a debug message with an exception. The exception message and stack trace will be included in the log output.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="ex">The exception to log.</param>
    /// <param name="line">The line number from which the log method was called.</param>
    public void Debug(object message, Exception ex, [CallerLineNumber] int line = 0) => LogError(LogLevel.DEBUG, message, ex, line);

    /// <summary>
    /// Logs an info message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="line">The line number from which the log method was called.</param>
    public void Info(object message, [CallerLineNumber] int line = 0) => Log(LogLevel.INFO, message, caller_line_number: line);

    /// <summary>
    /// Logs an info message with an exception. The exception message and stack trace will be included in the log output.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="ex">The exception to log.</param>
    /// <param name="line">The line number from which the log method was called.</param>
    public void Info(object message, Exception ex, [CallerLineNumber] int line = 0) => LogError(LogLevel.INFO, message, ex, line);

    /// <summary>
    /// Logs a warning message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="line">The line number from which the log method was called.</param>
    public void Warn(object message, [CallerLineNumber] int line = 0) => Log(LogLevel.WARN, message, caller_line_number: line);

    /// <summary>
    /// Logs a warning message with an exception. The exception message and stack trace will be included in the log output.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="ex">The exception to log.</param>
    /// <param name="line">The line number from which the log method was called.</param>
    public void Warn(object message, Exception ex, [CallerLineNumber] int line = 0) => LogError(LogLevel.WARN, message, ex, line);

    /// <summary>
    /// Logs an error message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="line">The line number from which the log method was called.</param>
    public void Error(object message, [CallerLineNumber] int line = 0) => Log(LogLevel.ERROR, message, caller_line_number: line);

    /// <summary>
    /// Logs an error message with an exception. The exception message and stack trace will be included in the log output.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="ex">The exception to log.</param>
    /// <param name="line">The line number from which the log method was called.</param>
    public void Error(object message, Exception ex, [CallerLineNumber] int line = 0) => LogError(LogLevel.ERROR, message, ex, line);

    /// <summary>
    /// Logs a fatal message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="line">The line number from which the log method was called.</param>
    public void Fatal(object message, [CallerLineNumber] int line = 0) => Log(LogLevel.FATAL, message, caller_line_number: line);

    /// <summary>
    /// Logs a fatal message with an exception. The exception message and stack trace will be included in the log output.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="ex">The exception to log.</param>
    /// <param name="line">The line number from which the log method was called.</param>
    public void Fatal(object message, Exception ex, [CallerLineNumber] int line = 0) => LogError(LogLevel.FATAL, message, ex, line);

    #region Statics for Logger Instances
    // Static methods for managing logger instances

    /// <summary>
    /// Gets the dictionary of all logger instances.
    /// </summary>
    public static Dictionary<string, ILogger> Loggers { get; } = new Dictionary<string, ILogger>();

    /// <summary>
    /// Gets a logger instance by name. If the logger does not exist, it will be created.
    /// </summary>
    /// <param name="name">The name of the logger.</param>
    /// <returns>The logger instance.</returns>
    public static ILogger GetLogger(string name)
    {
        if (!Loggers.ContainsKey(name))
        {
            Loggers[name] = new Logger(name);
        }
        return Loggers[name];
    }

    #endregion Statics for Logger Instances

    #endregion Public Methods
}

#endregion Logger Class

#region ILogger Interface

/// <summary>
/// Interface for a logger that supports different log levels and exception logging.
/// </summary>
public interface ILogger
{
    /// <summary>
    /// Gets or sets the configuration for the logger, including output settings and log level thresholds.
    /// </summary>
    ILoggerConfiguration Config { get; set; }
    /// <summary>
    /// Logs a trace message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="line">The line number from which the log method was called (automatically provided by the compiler).</param>
    void Trace(object message, [CallerLineNumber] int line = 0);
    /// <summary>
    /// Logs a trace message with an associated exception. The exception message and stack trace will be included in the log output.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="ex">The exception to log.</param>
    /// <param name="line">The line number from which the log method was called (automatically provided by the compiler).</param>
    void Trace(object message, Exception ex, [CallerLineNumber] int line = 0);
    /// <summary>
    /// Logs a debug message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="line">The line number from which the log method was called (automatically provided by the compiler).</param>
    void Debug(object message, [CallerLineNumber] int line = 0);
    /// <summary>
    /// Logs a debug message with an associated exception. The exception message and stack trace will be included in the log output.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="ex">The exception to log.</param>
    /// <param name="line">The line number from which the log method was called (automatically provided by the compiler).</param>
    void Debug(object message, Exception ex, [CallerLineNumber] int line = 0);
    /// <summary>
    /// Logs an informational message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="line">The line number from which the log method was called (automatically provided by the compiler).</param>
    void Info(object message, [CallerLineNumber] int line = 0);
    /// <summary>
    /// Logs an informational message with an associated exception. The exception message and stack trace will be included in the log output.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="ex">The exception to log.</param>
    /// <param name="line">The line number from which the log method was called (automatically provided by the compiler).</param>
    void Info(object message, Exception ex, [CallerLineNumber] int line = 0);
    /// <summary>
    /// Logs a warning message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="line">The line number from which the log method was called (automatically provided by the compiler).</param>
    void Warn(object message, [CallerLineNumber] int line = 0);
    /// <summary>
    /// Logs a warning message with an associated exception. The exception message and stack trace will be included in the log output.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="ex">The exception to log.</param>
    /// <param name="line">The line number from which the log method was called (automatically provided by the compiler).</param>
    void Warn(object message, Exception ex, [CallerLineNumber] int line = 0);
    /// <summary>
    /// Logs an error message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="line">The line number from which the log method was called (automatically provided by the compiler).</param>
    void Error(object message, [CallerLineNumber] int line = 0);
    /// <summary>
    /// Logs an error message with an associated exception. The exception message and stack trace will be included in the log output.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="ex">The exception to log.</param>
    /// <param name="line">The line number from which the log method was called (automatically provided by the compiler).</param>
    void Error(object message, Exception ex, [CallerLineNumber] int line = 0);
    /// <summary>
    /// Logs a fatal message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="line">The line number from which the log method was called (automatically provided by the compiler).</param>
    void Fatal(object message, [CallerLineNumber] int line = 0);
    /// <summary>
    /// Logs a fatal message with an associated exception. The exception message and stack trace will be included in the log output.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="ex">The exception to log.</param>
    /// <param name="line">The line number from which the log method was called (automatically provided by the compiler).</param>
    void Fatal(object message, Exception ex, [CallerLineNumber] int line = 0);
}

#endregion ILogger Interface