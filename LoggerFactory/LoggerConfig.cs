using Ryuji.App.Core.Consts;
using Ryuji.App.Core.Containers;
using Ryuji.App.Core.Json;

namespace Ryuji.App.Core.LoggerFactory;

#region Enums

/// <summary>
/// Defines the types of outputs available for logging.
/// </summary>
public enum OutputType
{
    /// <summary>
    /// Output log messages to the console.
    /// </summary>
    Console,
    /// <summary>
    /// Output log messages to a file.
    /// </summary>
    File,
    /// <summary>
    /// No output target is configured.
    /// </summary>
    Unset
}

/// <summary>
/// Defines the modes for handling log files.
/// </summary>
public enum LogFileMode
{
    /// <summary>
    /// Append log messages to the existing log file. Automatically roll over to a new file when the maximum file size is reached.
    /// </summary>
    Append,
    /// <summary>
    /// Overwrite the existing log file without rolling over to a new file when the maximum file size is reached.
    /// </summary>
    Overwrite,
    /// <summary>
    /// Create a new log file for each day.
    /// </summary>
    Daily
}

#endregion Enums

#region LoggerConfig Class

/// <summary>
/// Represents the configuration for the logger, including output settings and namespaces.
/// </summary>
public class LoggerConfig : ILoggerConfig
{
    #region Class Members

    /// <summary>
    /// Configuration for console output.
    /// </summary>
    public OutputConfig ConsoleOutput { get; set; } = new OutputConfig();
    /// <summary>
    /// Configuration for file outputs.
    /// </summary>
    public List<OutputConfig> FileOutputs { get; set; } = new List<OutputConfig>();
    private readonly List<NameSpace> _nameSpaces = new List<NameSpace>();
    private JsonHelper Json_Helper;

    #endregion Class Members

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="LoggerConfig"/> class.
    /// </summary>
    public LoggerConfig()
    {
        LoadLoggerConfig();
        if (Json_Helper is null)
            Json_Helper = new JsonHelper();
    }

    #endregion Constructor

    #region Private Methods

    private ConfigurationFile LoadConfigFromJson(string log_config_json)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(log_config_json) || !File.Exists(log_config_json))
                throw new InvalidOperationException($"Logger configuration file not found: {log_config_json}");

            Json_Helper = new JsonHelper(log_config_json);
            var logger_config = Json_Helper.DeserializeJsonContent<ConfigurationFile>();

            if (logger_config is null)
                throw new InvalidOperationException($"Failed to deserialize logger configuration from file: {log_config_json}");

            return logger_config;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{LoggerFactoryConsts.COLOR_ERROR}Error loading logger configuration from JSON: {ex.Message}{LoggerFactoryConsts.COLOR_RESET}");
            return new ConfigurationFile(); // Return an empty configuration in case of error
        }
    }

    private void LoadOutputSettings(List<ConfigurationFile.Output> outputs)
    {
        foreach (var output in outputs)
        {
            try
            {
                OutputType output_type = ObjectToOutputType(output.Type);
                LogLevel minLogLevel = ObjectToLogLevel(output.MinLogLevel);
                LogLevel maxLogLevel = ObjectToLogLevel(output.MaxLogLevel);

                if (output_type == OutputType.Console)
                {
                    ConsoleOutput.IsConsole = true;
                    ConsoleOutput.MinLogLevel = minLogLevel;
                    ConsoleOutput.MaxLogLevel = maxLogLevel;
                    ConsoleOutput.Format = output.Format ?? LoggerFactoryConsts.DEFAULT_CONSOLE_LOG_FORMAT;
                    ConsoleOutput.TimestampFormat = output.TimestampFormat ?? LoggerFactoryConsts.DEFAULT_DATETIME_FORMAT;
                    ConsoleOutput.ColorHighlight = output.ColorHighlight;
                }
                else if (output_type == OutputType.File)
                {
                    if (string.IsNullOrWhiteSpace(output.LogFileName) || string.IsNullOrWhiteSpace(output.LogFilePath))
                        throw new InvalidOperationException("Log file name and path must be specified for file outputs.");

                    if (!Directory.Exists(output.LogFilePath))
                        Directory.CreateDirectory(output.LogFilePath);

                    // Convert values to appropriate types
                    LogFileMode logFileMode = ObjectToLogFileMode(output.Mode);
                    long maxFileSize = ObjectToMaxFileSize(output.MaxFileSize);

                    if (maxFileSize > 0 && maxFileSize < 100)   // Extremely small file size might cause a problem with log rotation.
                        throw new InvalidOperationException("Maximum file size must be at least 100 bytes if specified.");

                    FileOutputs.Add(new OutputConfig
                    {
                        IsConsole = false,
                        MinLogLevel = minLogLevel,
                        MaxLogLevel = maxLogLevel,
                        LogFileName = output.LogFileName,
                        LogFilePath = output.LogFilePath,
                        Mode = logFileMode,
                        MaxFileSize = maxFileSize,
                        Format = output.Format ?? LoggerFactoryConsts.DEFAULT_FILE_LOG_FORMAT,
                        TimestampFormat = output.TimestampFormat ?? LoggerFactoryConsts.DEFAULT_DATETIME_FORMAT
                    });
                }
                else
                {
                    throw new InvalidOperationException($"Unsupported output type: {output.Type}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{LoggerFactoryConsts.COLOR_ERROR}Error configuring logger output: {ex.Message}{LoggerFactoryConsts.COLOR_RESET}");
            }
        }
    }

    #region Helper Methods

    private OutputType ObjectToOutputType(object output_type)
    {
        try
        {
            output_type = Json_Helper.UnwrapJsonValue(output_type) ?? throw new ArgumentNullException(nameof(output_type), "Output type cannot be null.");
            object output_type_type = output_type.GetType();

            if (output_type_type is Type t && t == typeof(OutputType))
                return (OutputType)output_type;
            if (output_type_type is Type t2 && t2 == typeof(string))
                return (OutputType)Enum.Parse(typeof(OutputType), (string)output_type, ignoreCase: true);
            if (output_type_type is Type t3 && t3 == typeof(int))
                return (OutputType)(int)output_type;
            else
                throw new InvalidOperationException($"Unsupported output type format: {output_type}");
        }
        catch (Exception ex)
        {
            throw new ArgumentException($"Failed to convert output type: {output_type}", ex);
        }
    }

    private LogFileMode ObjectToLogFileMode(object log_file_mode)
    {
        try
        {
            log_file_mode = Json_Helper.UnwrapJsonValue(log_file_mode) ?? throw new ArgumentNullException(nameof(log_file_mode), "Log file mode cannot be null.");
            object log_file_mode_type = log_file_mode.GetType();

            if (log_file_mode_type is Type t && t == typeof(LogFileMode))
                return (LogFileMode)log_file_mode;
            if (log_file_mode_type is Type t2 && t2 == typeof(string))
                return (LogFileMode)Enum.Parse(typeof(LogFileMode), (string)log_file_mode, ignoreCase: true);
            if (log_file_mode_type is Type t3 && t3 == typeof(int))
                return (LogFileMode)(int)log_file_mode;
            else
                throw new InvalidOperationException($"Unsupported log file mode format: {log_file_mode}");
        }
        catch (Exception ex)
        {
            throw new ArgumentException($"Failed to convert log file mode: {log_file_mode}", ex);
        }
    }

    private int ObjectToMaxFileSize(object max_file_size)
    {
        try
        {
            max_file_size = Json_Helper.UnwrapJsonValue(max_file_size) ?? throw new ArgumentNullException(nameof(max_file_size), "Max file size cannot be null.");
            object max_file_size_type = max_file_size.GetType();

            if (max_file_size_type is Type t && t == typeof(int))
                return (int)max_file_size;
            else if (max_file_size_type is Type t2 && t2 == typeof(string))
            {
                string size_str = max_file_size.ToString()?.ToUpper() ?? throw new InvalidOperationException("Max file size string is null or empty.");
                if (size_str.EndsWith("KB") || size_str.EndsWith("K"))
                {
                    double size_value = double.Parse(size_str.TrimEnd('K', 'B')) * 1024;
                    return (int)size_value;
                }
                else if (size_str.EndsWith("MB") || size_str.EndsWith("M"))
                {
                    double size_value = double.Parse(size_str.TrimEnd('M', 'B')) * 1024 * 1024;
                    return (int)size_value;
                }
                else if (size_str.EndsWith("GB") || size_str.EndsWith("G"))
                {
                    double size_value = double.Parse(size_str.TrimEnd('G', 'B')) * 1024 * 1024 * 1024;
                    return (int)size_value;
                }
                else
                {
                    return int.Parse(size_str); // Assume it's in bytes if no unit is specified
                }
            }
            else
                throw new InvalidOperationException($"Unsupported max file size format: {max_file_size}");
        }
        catch (Exception ex)
        {
            throw new ArgumentException($"Failed to convert max file size: {max_file_size}", ex);
        }
    }

    private void LoadNameSpaceSettings(List<ConfigurationFile.NameSpace> nameSpaces)
    {
        if (nameSpaces != null && nameSpaces.Count > 0)
        {
            foreach (var nameSpace in nameSpaces)
            {
                try
                {
                    NameSpace ns = new NameSpace
                    {
                        Name = nameSpace.Name,
                        MinLogLevel = ObjectToLogLevel(nameSpace.MinLogLevel),
                        MaxLogLevel = ObjectToLogLevel(nameSpace.MaxLogLevel)
                    };

                    _nameSpaces.Add(ns);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"{LoggerFactoryConsts.COLOR_ERROR}Error loading namespace settings: {ex.Message}{LoggerFactoryConsts.COLOR_RESET}");
                }
            }
        }
    }

    #endregion Helper Methods

    #endregion Private Methods

    #region Public Methods

    /// <summary>
    /// Loads the logger configuration from the specified path or the default configuration.
    /// </summary>
    /// <param name="logConfigPath">The path to the logger configuration file. If null, the default configuration will be used.</param>
    /// <exception cref="ArgumentException">Thrown when the specified log configuration file cannot be loaded or parsed.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the log configuration file contains unsupported or invalid settings.</exception>
    public void LoadLoggerConfig(string? logConfigPath = null)
    {
        try
        {
            Config config = App.ConfigManager.GetConfig();
            string log_config_json = logConfigPath ?? config.Logger.LogConfig ?? string.Empty;
            ConfigurationFile logger_config = LoadConfigFromJson(log_config_json);
            LoadOutputSettings(logger_config.Outputs);
            LoadNameSpaceSettings(logger_config.NameSpaces);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{LoggerFactoryConsts.COLOR_ERROR}Error loading logger configuration: {ex.Message}{LoggerFactoryConsts.COLOR_RESET}");
        }
    }

    /// <summary>
    /// Finds the minimum log level for the specified output and target namespace, considering both the output's configured minimum log level and any namespace-specific overrides.
    /// </summary>
    /// <param name="output_log_level">The output log level for which to determine the minimum log level.</param>
    /// <param name="target_namespace">The target namespace for which to determine the minimum log level.</param>
    /// <param name="ns">An optional namespace object to use for determining the minimum log level. If null, the namespace will be looked up based on the target namespace.</param>
    /// <returns>The minimum log level for the specified output. If a namespace-specific override exists, it will be returned; otherwise, the output's configured minimum log level will be returned.</returns>
    public LogLevel FindMinLogLevel(LogLevel output_log_level, string target_namespace, NameSpace? ns = null)
    {
        ns ??= FindNameSpace(target_namespace);
        if (ns != null) return ns.MinLogLevel;
        else return output_log_level;
    }

    /// <summary>
    /// Finds the maximum log level for the specified output log level and target namespace, considering both the output's configured maximum log level and any namespace-specific overrides.
    /// </summary>
    /// <param name="output_log_level">The output log level for which to determine the maximum log level.</param>
    /// <param name="target_namespace">The target namespace for which to determine the maximum log level.</param>
    /// <param name="ns">An optional namespace object to use for determining the maximum log level. If null, the namespace will be looked up based on the target namespace.</param>
    /// <returns>The maximum log level for the specified output. If a namespace-specific override exists, it will be returned; otherwise, the output's configured maximum log level will be returned.</returns>
    public LogLevel FindMaxLogLevel(LogLevel output_log_level, string target_namespace, NameSpace? ns = null)
    {
        ns ??= FindNameSpace(target_namespace);
        if (ns != null) return ns.MaxLogLevel;
        else return output_log_level;
    }

    /// <summary>
    /// Finds the log settings for the namespace that matches the specified target namespace.
    /// </summary>
    /// <param name="target_namespace">The target namespace for which to find the corresponding namespace object.</param>
    /// <returns>The NameSpace object that matches the specified target namespace, or null if no match is found.</returns>
    public NameSpace? FindNameSpace(string target_namespace)
    {
        foreach (var nameSpace in _nameSpaces)
            if (target_namespace.StartsWith(nameSpace.Name))
                return nameSpace;

        return null;
    }

    /// <summary>
    /// Converts an object representing a log level into a LogLevel enum value.
    /// </summary>
    /// <param name="log_level">The object representing the log level to convert.</param>
    /// <returns>The corresponding LogLevel enum value.</returns>
    /// <exception cref="ArgumentException">Thrown when the log level cannot be converted to a LogLevel enum value.</exception>
    public LogLevel ObjectToLogLevel(object log_level)
    {
        try
        {
            log_level = Json_Helper.UnwrapJsonValue(log_level) ?? throw new ArgumentNullException(nameof(log_level), "Log level cannot be null.");
            object log_level_type = log_level.GetType() ?? typeof(object);

            if (log_level_type is Type t && t == typeof(LogLevel))
                return (LogLevel)log_level;
            if (log_level_type is Type t2 && t2 == typeof(string))
                return (LogLevel)Enum.Parse(typeof(LogLevel), (string)log_level, ignoreCase: true);
            if (log_level_type is Type t3 && t3 == typeof(int))
                return (LogLevel)(int)log_level;
            else
                throw new InvalidOperationException($"Unsupported log level type: {log_level_type}");
        }
        catch (Exception ex)
        {
            throw new ArgumentException($"Failed to convert log level: {log_level}", ex);
        }
    }

    #endregion Public Methods
}

#endregion LoggerConfig Class

#region ILoggerConfig Interface

/// <summary>
/// Defines the contract for logger configuration, including output settings and methods for determining log levels.
/// </summary>
public interface ILoggerConfig
{
    /// <summary>
    /// Gets or sets the configuration for console output.
    /// </summary>
    OutputConfig ConsoleOutput { get; set; }

    /// <summary>
    /// Gets or sets the list of configurations for file outputs.
    /// </summary>
    List<OutputConfig> FileOutputs { get; set; }

    /// <summary>
    /// Loads the logger configuration from the specified path.
    /// </summary>
    /// <param name="logger_config_path">The path to the logger configuration file. If null, a default path will be used.</param>
    void LoadLoggerConfig(string? logger_config_path = null);

    /// <summary>
    /// Finds the minimum log level for the specified output and target namespace.
    /// </summary>
    /// <param name="output_log_level">The log level configured for the output.</param>
    /// <param name="target_namespace">The target namespace for which to find the minimum log level.</param>
    /// <param name="ns">An optional namespace object to use for determining the minimum log level. If null, the namespace will be looked up based on the target namespace.</param>
    /// <returns>The minimum log level for the specified output. If a namespace-specific override exists, it will be returned; otherwise, the output's configured minimum log level will be returned.</returns>
    LogLevel FindMinLogLevel(LogLevel output_log_level, string target_namespace, NameSpace? ns = null);

    /// <summary>
    /// Finds the maximum log level for the specified output and target namespace.
    /// </summary>
    /// <param name="output_log_level">The log level configured for the output.</param>
    /// <param name="target_namespace">The target namespace for which to find the maximum log level.</param>
    /// <param name="ns">An optional namespace object to use for determining the maximum log level. If null, the namespace will be looked up based on the target namespace.</param>
    /// <returns>The maximum log level for the specified output. If a namespace-specific override exists, it will be returned; otherwise, the output's configured maximum log level will be returned.</returns>
    LogLevel FindMaxLogLevel(LogLevel output_log_level, string target_namespace, NameSpace? ns = null);

    /// <summary>
    /// Finds the log settings for the namespace that matches the specified target namespace.
    /// </summary>
    /// <param name="target_namespace">The target namespace for which to find the corresponding namespace object.</param>
    /// <returns>The NameSpace object that matches the specified target namespace, or null if no match is found.</returns>
    NameSpace? FindNameSpace(string target_namespace);

    /// <summary>
    /// Converts an object representing a log level into a LogLevel enum value.
    /// </summary>
    /// <param name="log_level">The object representing the log level to convert.</param>
    /// <returns>The corresponding LogLevel enum value.</returns>
    /// <exception cref="ArgumentException">Thrown when the log level cannot be converted to a LogLevel enum value.</exception>
    LogLevel ObjectToLogLevel(object log_level);
}

#endregion ILoggerConfig Interface